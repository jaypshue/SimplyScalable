using System;
using System.IO;
using System.Text;
using SimplyScalable.Workspace.Models;

namespace SimplyScalable.Workspace.Services
{
    public class WorkspaceStateLoader
    {
        /// <summary>
        /// Load workspace state from docs/CURRENT_STATE.md under the provided workspace root.
        /// If the file does not exist, returns an empty WorkspaceState.
        /// </summary>
        public WorkspaceState Load(string workspaceRoot)
        {
            if (workspaceRoot is null)
                throw new ArgumentNullException(nameof(workspaceRoot));

            var docs = Path.Combine(workspaceRoot, "docs");
            var stateFile = Path.Combine(docs, "CURRENT_STATE.md");

            if (!File.Exists(stateFile))
            {
                return new WorkspaceState();
            }

            var lines = File.ReadAllLines(stateFile);

            var sbGoal = new StringBuilder();
            var sbCurrentTask = new StringBuilder();
            var sbStatus = new StringBuilder();
            var sbDecisions = new StringBuilder();
            var sbNextStep = new StringBuilder();
            var sbOpenQuestions = new StringBuilder();

            StringBuilder? active = null;

            for (int i = 0; i < lines.Length; i++)
            {
                var raw = lines[i];
                var trimmedStart = raw.TrimStart();

                if (trimmedStart.Length > 0 && trimmedStart[0] == '#')
                {
                    // Extract heading text after leading '#' characters
                    var heading = trimmedStart.TrimStart('#').Trim();
                    // Remove trailing ':' if present
                    var colonIndex = heading.IndexOf(':');
                    if (colonIndex >= 0)
                        heading = heading.Substring(0, colonIndex).Trim();

                    var key = heading.ToLowerInvariant();

                    switch (key)
                    {
                        case "goal":
                            active = sbGoal;
                            break;
                        case "current task":
                            active = sbCurrentTask;
                            break;
                        case "status":
                            active = sbStatus;
                            break;
                        case "decisions":
                            active = sbDecisions;
                            break;
                        case "next step":
                            active = sbNextStep;
                            break;
                        case "open questions":
                            active = sbOpenQuestions;
                            break;
                        default:
                            // Unknown heading: ignore section until a known heading appears
                            active = null;
                            break;
                    }

                    continue;
                }

                if (active is not null)
                {
                    active.AppendLine(raw);
                }
            }

            static string Normalize(StringBuilder b)
            {
                if (b.Length == 0) return string.Empty;
                return b.ToString().TrimEnd('\r', '\n');
            }

            return new WorkspaceState
            {
                Goal = Normalize(sbGoal),
                CurrentTask = Normalize(sbCurrentTask),
                Status = Normalize(sbStatus),
                Decisions = Normalize(sbDecisions),
                NextStep = Normalize(sbNextStep),
                OpenQuestions = Normalize(sbOpenQuestions)
            };
        }
    }
}
