namespace BuilderX.Abstractions.Models
{
    public class FolderInfo
    {
        /// <summary>
        /// Folder name.
        /// Example: Services
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Default selected folder.
        /// </summary>
        public bool IsSelected { get; set; }

        /// <summary>
        /// Default selected folder.
        /// </summary>
        public bool IsDefault { get; set; }

        /// <summary>
        /// Default selected folder.
        /// </summary>
        public string RelativePath { get; set; } = string.Empty;
    }
}
