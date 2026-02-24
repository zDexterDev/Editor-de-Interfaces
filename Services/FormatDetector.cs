using System;
using System.Collections.Generic;
using System.Linq;

namespace PatcherEditor.Services
{
    public class FormatDetector
    {
        private readonly List<IFileFormat> _formats;

        public FormatDetector()
        {
            _formats = new List<IFileFormat>
            {
                new PatcherSkinFormat(),
                new PerfectWorldUIFormat()
            };
        }

        public IFileFormat Detect(string filePath)
        {
            return _formats.FirstOrDefault(f => f.CanParse(filePath));
        }
        
        public IFileFormat GetFormatByName(string name)
        {
             return _formats.FirstOrDefault(f => f.Name == name);
        }
    }
}
