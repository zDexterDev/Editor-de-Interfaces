using System.Collections.Generic;
using System.Xml.Serialization;

namespace PatcherEditor.Models
{
    [XmlRoot("Component")]
    public class ComponentPackage
    {
        public string Name { get; set; } = "Unnamed Component";
        public string Description { get; set; } = "";
        public string Author { get; set; } = "";
        public string Version { get; set; } = "1.0";
        
        [XmlArray("Controls")]
        [XmlArrayItem("Control")]
        public List<ControlData> Controls { get; set; } = new List<ControlData>();
    }
}
