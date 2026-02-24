using System;
using System.IO;
using System.Xml.Serialization;
using PatcherEditor.Models;

namespace PatcherEditor.Services
{
    public static class ComponentService
    {
        public static void SaveComponent(ComponentPackage package, string filePath)
        {
            var serializer = new XmlSerializer(typeof(ComponentPackage));
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                serializer.Serialize(stream, package);
            }
        }

        public static ComponentPackage LoadComponent(string filePath)
        {
            if (!File.Exists(filePath)) throw new FileNotFoundException("Arquivo de componente não encontrado", filePath);

            var serializer = new XmlSerializer(typeof(ComponentPackage));
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                return (ComponentPackage)serializer.Deserialize(stream);
            }
        }
    }
}
