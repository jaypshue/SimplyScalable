using System;
using System.Collections.Generic;
using System.Text;
using SimplyScalable.Workspace.Models;


namespace SimplyScalable.Workspace.Interfaces
{
    public interface IWorkspaceLoader
    {
        Models.Workspace Load(string folder);
    }
}