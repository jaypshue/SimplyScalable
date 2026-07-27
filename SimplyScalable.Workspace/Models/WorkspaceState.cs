namespace SimplyScalable.Workspace.Models
{
    public class WorkspaceState
    {
        public string Goal { get; init; } = string.Empty;

        public string CurrentTask { get; init; } = string.Empty;

        public string Status { get; init; } = string.Empty;

        public string Decisions { get; init; } = string.Empty;

        public string NextStep { get; init; } = string.Empty;

        public string OpenQuestions { get; init; } = string.Empty;
    }
}
