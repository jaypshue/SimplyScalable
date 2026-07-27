using SimplyScalable.Workspace.Interfaces;
using WorkspaceModel = SimplyScalable.Workspace.Models.Workspace;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;


namespace SimplyScalable.Workspace.Services
{
    public class WorkspaceLoader : IWorkspaceLoader
    {
        public WorkspaceModel Load(string folder)
        {
            // If a file path was provided, treat its parent directory as the workspace root
            string root;

            if (File.Exists(folder))
            {
                root = Path.GetDirectoryName(Path.GetFullPath(folder)) ?? throw new DirectoryNotFoundException(folder);
            }
            else if (Directory.Exists(folder))
            {
                root = Path.GetFullPath(folder);
            }
            else
            {
                throw new DirectoryNotFoundException(folder);
            }

            // Discover solution file at the root only. Prefer .slnx over .sln
            string? solutionFile = null;

            var slnx = Directory.GetFiles(root, "*.slnx", SearchOption.TopDirectoryOnly).FirstOrDefault();
            if (!string.IsNullOrEmpty(slnx))
                solutionFile = slnx;
            else
            {
                var sln = Directory.GetFiles(root, "*.sln", SearchOption.TopDirectoryOnly).FirstOrDefault();
                if (!string.IsNullOrEmpty(sln))
                    solutionFile = sln;
            }

            // Discover projects recursively
            var projectFiles = Directory.GetFiles(root, "*.csproj", SearchOption.AllDirectories);
            var projects = new List<SimplyScalable.Workspace.Models.ProjectInfo>(projectFiles.Length);

            foreach (var proj in projectFiles)
            {
                projects.Add(new SimplyScalable.Workspace.Models.ProjectInfo
                {
                    Name = Path.GetFileNameWithoutExtension(proj),
                    Path = Path.GetFullPath(proj)
                });
            }

            return new WorkspaceModel
            {
                RootFolder = root,
                SolutionFile = solutionFile,
                Projects = projects.AsReadOnly(),
                // Documents intentionally left empty for now (per requirements)
            };
        }
    }
}
