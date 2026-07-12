namespace BuilderX.Abstractions.Models
{
    public class PackageInfo
    {
        /// <summary>
        /// Package name.
        /// Example: Dapper
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional version.
        /// Example: 2.1.66
        /// </summary>
        public string Version { get; set; } = string.Empty;

        /// <summary>
        /// Install package?
        /// </summary>
        public bool IsSelected { get; set; }
    }
}

