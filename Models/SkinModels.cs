using System.Collections.Generic;
using System.Xml.Serialization;

namespace PatcherEditor.Models
{
    [XmlRoot("Skin")]
    public class SkinConfig
    {
        public ConfigData Config { get; set; } = new ConfigData();
        public string Background { get; set; } = "";
        public ColorsData Colors { get; set; } = new ColorsData();
        
        [XmlArray("Controls")]
        [XmlArrayItem("Control")]
        public List<ControlData> Controls { get; set; } = new List<ControlData>();
    }

    public class ConfigData
    {
        public int WindowWidth { get; set; } = 1280;
        public int WindowHeight { get; set; } = 720;
    }

    public class ColorsData
    {
        public string TextDefault { get; set; } = "#FFFFFF";
        public string TextHighlight { get; set; } = "#FFCC00";
        public string ProgressBarForeground { get; set; } = "#FF2A9D4E";
        public string ProgressBarBackground { get; set; } = "#CC000000";
    }

    public class ControlData
    {
        [XmlAttribute] public string Name { get; set; } = "NewControl";
        [XmlAttribute] public int X { get; set; }
        [XmlAttribute] public int Y { get; set; }
        [XmlAttribute] public int Width { get; set; } = 100;
        [XmlAttribute] public int Height { get; set; } = 50;

        public string ImageNormal { get; set; }
        public string ImageHover { get; set; }
        public string ImagePressed { get; set; }
        public string ImageDisabled { get; set; }
        [XmlIgnore] public string Text { get; set; } = "";
        [XmlIgnore] public string ControlType { get; set; } = "";

        // Editor properties (not part of original skin format, but useful to persist if possible)
        [XmlAttribute] public bool IsVisible { get; set; } = true;
        [XmlAttribute] public bool IsLocked { get; set; } = false;

        [XmlArray("Children")]
        [XmlArrayItem("Control")]
        public List<ControlData> Children { get; set; } = new List<ControlData>();
    }
}
