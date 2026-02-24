using System.Collections.Generic;

namespace PatcherEditor.Models
{
    // Represents an abstract document that can be edited in the application
    // regardless of whether it's a Patcher Skin or a generic Interface XML
    public class EditorDocument
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public string Background { get; set; }
        public List<ControlData> Controls { get; set; } = new List<ControlData>();
        
        // Metadata to help identify source
        public string FilePath { get; set; }
        public PatcherEditor.Services.IFileFormat SourceFormat { get; set; }
        
        // To preserve original specific data that doesn't map to generic controls
        public object OriginalModel { get; set; }
    }
}
