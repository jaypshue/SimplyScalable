
namespace SimplyScalable.Workspace.Models
{
    public class WorkspaceType
    {
        public string Name { get; init; } = "";

        public string RootFolder { get; init; } = "";

        public string? SolutionFile { get; init; }

        public IReadOnlyList<ProjectInfo> Projects { get; init; }
            = [];

        public IReadOnlyList<DocumentInfo> Documents { get; init; }
            = [];
    }
}
