
namespace SimplyScalable.Workspace.Models
{
    public class Workspace
    {
        public string RootFolder { get; init; } = "";

        public string? SolutionFile { get; init; }

        public IReadOnlyList<ProjectInfo> Projects { get; init; }
            = [];

        public IReadOnlyList<DocumentInfo> Documents { get; init; }
            = [];
    }
}
