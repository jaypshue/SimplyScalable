# SimplyScalable Workbench Architecture Principles

## Philosophy

- Build only what is needed.
- Applications drive platform evolution.
- Favor simple over flexible until flexibility is required.

## Workspace

- Represents facts discovered from the filesystem.
- Contains no AI-generated information.
- Contains no derived summaries.
- Contains no UI state.

## Workbench

- Responsible for user interaction.
- Responsible for restoring developer context.
- Responsible for preserving developer context.

## Long-Term Goal

Eliminate project context loss by automatically preserving and restoring developer intent.
