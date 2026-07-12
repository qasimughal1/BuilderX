namespace BuilderX.Abstractions.Models
{
    public class ProjectReferenceInfo
    {
        public string Name { get; set; } = string.Empty;

        public string ProjectFile { get; set; } = string.Empty;

        public bool IsSelected { get; set; }

        public string RelativePath { get; set; } = string.Empty;
    }
}