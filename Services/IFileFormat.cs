using PatcherEditor.Models;

namespace PatcherEditor.Services
{
    public interface IFileFormat
    {
        string Name { get; }
        string[] Extensions { get; }
        
        // Checks if this format handler can parse the given file
        bool CanParse(string filePath);
        
        // Parses file into a generic EditorDocument
        EditorDocument Load(string filePath);
        
        // Saves generic EditorDocument back to the specific format
        void Save(EditorDocument doc, string filePath);
    }
}
