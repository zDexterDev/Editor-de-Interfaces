using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PfimNs = Pfim;

namespace PatcherEditor.Services
{
    public static class ImageLoaderService
    {
        public static ImageSource? Load(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;

            try
            {
                var ext = Path.GetExtension(path).ToLowerInvariant();

                if (ext == ".dds" || ext == ".tga")
                {
                    try
                    {
                        return LoadWithPfim(path);
                    }
                    catch
                    {
                        // Algumas variantes podem falhar no Pfim; tenta decoder padrao do WPF.
                        return LoadWithWpfDecoder(path);
                    }
                }

                return LoadWithWpfDecoder(path);
            }
            catch
            {
                return null;
            }
        }

        private static BitmapImage LoadWithWpfDecoder(string path)
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(path);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }

        private static BitmapSource LoadWithPfim(string path)
        {
            PfimNs.IImage? image = null;
            var ext = Path.GetExtension(path).ToLowerInvariant();

            var data = File.ReadAllBytes(path);
            using var stream = new MemoryStream(data);

            if (ext == ".dds")
            {
                image = PfimNs.Dds.Create(stream, new PfimNs.PfimConfig());
            }
            else if (ext == ".tga")
            {
                image = PfimNs.Targa.Create(stream, new PfimNs.PfimConfig());
            }

            if (image == null) throw new Exception("Unsupported image format");

            using (image)
            {
                PixelFormat format;

                switch (image.Format)
                {
                    case PfimNs.ImageFormat.Rgba32:
                        format = PixelFormats.Bgra32;
                        break;
                    case PfimNs.ImageFormat.Rgb24:
                        format = PixelFormats.Bgr24;
                        break;
                    case PfimNs.ImageFormat.R5g5b5:
                        format = PixelFormats.Bgr555;
                        break;
                    case PfimNs.ImageFormat.R5g6b5:
                        format = PixelFormats.Bgr565;
                        break;
                    case PfimNs.ImageFormat.Rgb8:
                        format = PixelFormats.Gray8;
                        break;
                    default:
                        format = PixelFormats.Bgra32;
                        break;
                }

                var bitmap = BitmapSource.Create(
                    image.Width,
                    image.Height,
                    96.0, 96.0,
                    format,
                    null,
                    image.Data,
                    image.Stride);

                bitmap.Freeze();
                return bitmap;
            }
        }
    }
}
