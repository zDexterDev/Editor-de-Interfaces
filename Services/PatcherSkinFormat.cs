using System;
using System.IO;
using System.Xml.Serialization;
using PatcherEditor.Models;

namespace PatcherEditor.Services
{
    public class PatcherSkinFormat : IFileFormat
    {
        public string Name => "Patcher Skin";
        public string[] Extensions => new[] { ".xml" };

        public bool CanParse(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                return false;

            try
            {
                // Simple check for root element
                using (var reader = new StreamReader(filePath))
                {
                    // Read first 500 chars to find <Skin>
                    char[] buffer = new char[500];
                    int read = reader.Read(buffer, 0, buffer.Length);
                    string content = new string(buffer, 0, read);
                    return content.Contains("<Skin>");
                }
            }
            catch
            {
                return false;
            }
        }

        public EditorDocument Load(string filePath)
        {
            var serializer = new XmlSerializer(typeof(SkinConfig));
            SkinConfig skin;

            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                skin = (SkinConfig)serializer.Deserialize(stream);
            }

            return new EditorDocument
            {
                Width = skin.Config.WindowWidth,
                Height = skin.Config.WindowHeight,
                Background = skin.Background,
                Controls = skin.Controls,
                FilePath = filePath,
                SourceFormat = this,
                OriginalModel = skin
            };
        }

        public void Save(EditorDocument doc, string filePath)
        {
            SkinConfig skin = doc.OriginalModel as SkinConfig ?? new SkinConfig();

            // Update properties
            skin.Config.WindowWidth = doc.Width;
            skin.Config.WindowHeight = doc.Height;
            skin.Background = doc.Background;
            skin.Controls = doc.Controls;

            var serializer = new XmlSerializer(typeof(SkinConfig));
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                serializer.Serialize(stream, skin);
            }
        }
    }
}
