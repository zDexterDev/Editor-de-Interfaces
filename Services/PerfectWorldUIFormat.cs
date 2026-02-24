using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using PatcherEditor.Models;

namespace PatcherEditor.Services
{
    public class PerfectWorldUIFormat : IFileFormat
    {
        public string Name => "Perfect World UI";
        public string[] Extensions => new[] { ".xml" };

        public bool CanParse(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                return false;
            }

            try
            {
                using var reader = new StreamReader(filePath);
                char[] buffer = new char[1000];
                int read = reader.Read(buffer, 0, buffer.Length);
                string content = new string(buffer, 0, read);
                return content.Contains("<DIALOG", StringComparison.OrdinalIgnoreCase) ||
                       content.Contains("<STILLIMAGEBUTTON", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public EditorDocument Load(string filePath)
        {
            XDocument doc;
            try
            {
                doc = XDocument.Load(filePath);
            }
            catch
            {
                doc = LoadWithSanitization(filePath);
            }

            return ParseDocument(doc, filePath);
        }

        public EditorDocument LoadFromString(string xmlContent, string sourcePath = "")
        {
            if (string.IsNullOrWhiteSpace(xmlContent))
            {
                return new EditorDocument
                {
                    Width = 1024,
                    Height = 768,
                    FilePath = sourcePath,
                    SourceFormat = this,
                    OriginalModel = new XDocument(new XElement("DIALOG"))
                };
            }

            int startIndex = xmlContent.IndexOf('<');
            if (startIndex > 0)
            {
                xmlContent = xmlContent.Substring(startIndex);
            }

            var doc = XDocument.Parse(xmlContent);
            return ParseDocument(doc, sourcePath);
        }

        private EditorDocument ParseDocument(XDocument doc, string filePath)
        {
            var result = new EditorDocument
            {
                FilePath = filePath,
                SourceFormat = this,
                OriginalModel = doc
            };

            var root = doc.Root;
            if (root != null)
            {
                result.Width = GetIntAttr(root, "w", "W", "width", "Width");
                result.Height = GetIntAttr(root, "h", "H", "height", "Height");
                result.Background = GetAttr(root, "image", "Image", "background", "Background", "BackImage", "bg") ?? "";

                if (string.IsNullOrWhiteSpace(result.Background))
                {
                    result.Background = TryExtractBackgroundFromImagePicture(root, result.Width, result.Height);
                }

                foreach (var element in root.Descendants())
                {
                    var control = ParseControl(element);
                    if (control != null)
                    {
                        result.Controls.Add(control);
                    }
                }
            }

            if (result.Width <= 0)
            {
                result.Width = 1024;
            }

            if (result.Height <= 0)
            {
                result.Height = 768;
            }

            return result;
        }

        private XDocument LoadWithSanitization(string filePath)
        {
            try
            {
                string content;
                using (var reader = new StreamReader(filePath, true))
                {
                    content = reader.ReadToEnd();
                }

                int startIndex = content.IndexOf('<');
                if (startIndex >= 0 && startIndex < content.Length)
                {
                    content = content.Substring(startIndex);
                }
                else
                {
                    content = content.Trim().Trim('\0');
                }

                using var stringReader = new StringReader(content);
                return XDocument.Load(stringReader);
            }
            catch (Exception ex)
            {
                return new XDocument(new XElement("Error", new XAttribute("Message", ex.Message)));
            }
        }

        private ControlData? ParseControl(XElement element)
        {
            string tag = element.Name.LocalName.ToUpperInvariant();
            if (tag != "STILLIMAGEBUTTON" && tag != "IMAGE" && tag != "IMAGEPICTURE" && tag != "LABEL" && tag != "EDIT" &&
                tag != "CHECKBOX" && tag != "RADIOBUTTON")
            {
                return null;
            }

            var control = new ControlData
            {
                Name = GetAttr(element, "Name", "name") ?? $"{tag}_{Guid.NewGuid():N}".Substring(0, 10),
                X = GetIntAttr(element, "x", "X", "Left", "left"),
                Y = GetIntAttr(element, "y", "Y", "Top", "top"),
                Width = GetIntAttr(element, "w", "W", "Width", "width"),
                Height = GetIntAttr(element, "h", "H", "Height", "height"),
                ImageNormal = GetAttr(element, "image", "Image", "BaseImage", "baseimage", "NormalImage", "normalimage") ?? "",
                ImageHover = GetAttr(element, "hintimage", "HintImage", "HoverImage", "hoverimage", "mouseinimage") ?? "",
                ImagePressed = GetAttr(element, "pressedimage", "PressedImage", "DownImage", "downimage", "mousedownimage") ?? "",
                ImageDisabled = GetAttr(element, "disabledimage", "DisableImage", "disableimage") ?? "",
                Text = GetAttr(element, "Text", "text", "Caption", "caption", "Title", "title", "String", "string") ?? "",
                ControlType = tag
            };

            var textNode = element.Elements().FirstOrDefault(x => x.Name.LocalName.Equals("Text", StringComparison.OrdinalIgnoreCase));
            if (textNode != null)
            {
                control.Text = GetAttr(textNode, "String", "string", "Text", "text", "Caption", "caption") ?? control.Text;
            }

            // Perfect World: imagens geralmente estão em Resource/*Image@FileName
            var resource = element.Elements().FirstOrDefault(x => x.Name.LocalName.Equals("Resource", StringComparison.OrdinalIgnoreCase));
            if (resource != null)
            {
                if (string.IsNullOrWhiteSpace(control.ImageNormal))
                {
                    control.ImageNormal =
                        GetAttrByLocalName(resource, "FrameImage", "FileName", "filename") ??
                        GetAttrByLocalName(resource, "FrameUpImage", "FileName", "filename") ??
                        "";
                }

                if (string.IsNullOrWhiteSpace(control.ImagePressed))
                {
                    control.ImagePressed = GetAttrByLocalName(resource, "FrameDownImage", "FileName", "filename") ?? "";
                }

                if (string.IsNullOrWhiteSpace(control.ImageHover))
                {
                    control.ImageHover = GetAttrByLocalName(resource, "FrameOnHoverImage", "FileName", "filename") ??
                                         GetAttrByLocalName(resource, "FrameHoverImage", "FileName", "filename") ??
                                         "";
                }
            }

            if (control.Width <= 0)
            {
                control.Width = 100;
            }

            if (control.Height <= 0)
            {
                control.Height = 30;
            }

            return control;
        }

        private static string TryExtractBackgroundFromImagePicture(XElement root, int dialogWidth, int dialogHeight)
        {
            var pictures = root.Elements()
                .Where(x => x.Name.LocalName.Equals("IMAGEPICTURE", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (pictures.Count == 0)
            {
                return "";
            }

            XElement? best = pictures.FirstOrDefault(x =>
            {
                var name = GetAttr(x, "Name", "name") ?? "";
                return name.Contains("bg", StringComparison.OrdinalIgnoreCase) ||
                       name.Contains("background", StringComparison.OrdinalIgnoreCase);
            });

            if (best == null && dialogWidth > 0 && dialogHeight > 0)
            {
                best = pictures.FirstOrDefault(x =>
                    GetIntAttr(x, "x", "X") == 0 &&
                    GetIntAttr(x, "y", "Y") == 0 &&
                    GetIntAttr(x, "Width", "width", "w", "W") >= dialogWidth &&
                    GetIntAttr(x, "Height", "height", "h", "H") >= dialogHeight);
            }

            best ??= pictures.FirstOrDefault();
            if (best == null)
            {
                return "";
            }

            var resource = best.Elements().FirstOrDefault(x => x.Name.LocalName.Equals("Resource", StringComparison.OrdinalIgnoreCase));
            return resource == null ? "" : (GetAttrByLocalName(resource, "FrameImage", "FileName", "filename") ?? "");
        }

        private static string? GetAttrByLocalName(XElement parent, string childLocalName, params string[] attrNames)
        {
            var child = parent.Elements().FirstOrDefault(x => x.Name.LocalName.Equals(childLocalName, StringComparison.OrdinalIgnoreCase));
            if (child == null)
            {
                return null;
            }

            return GetAttr(child, attrNames);
        }

        private static string? GetAttr(XElement element, params string[] names)
        {
            foreach (var name in names)
            {
                var attr = element.Attribute(name);
                if (attr != null)
                {
                    return attr.Value;
                }
            }

            return null;
        }

        private static int GetIntAttr(XElement element, params string[] names)
        {
            string? raw = GetAttr(element, names);
            return int.TryParse(raw, out int value) ? value : 0;
        }

        public void Save(EditorDocument doc, string filePath)
        {
            var settings = new System.Xml.XmlWriterSettings
            {
                Indent = true,
                OmitXmlDeclaration = true,
                Encoding = System.Text.Encoding.Unicode
            };

            if (doc.OriginalModel is XDocument xdoc)
            {
                using (var writer = System.Xml.XmlWriter.Create(filePath, settings))
                {
                    xdoc.Save(writer);
                }
            }
            else
            {
                var newDoc = new XDocument(new XElement("DIALOG"));
                using (var writer = System.Xml.XmlWriter.Create(filePath, settings))
                {
                    newDoc.Save(writer);
                }
            }
        }
    }
}
