# SimplyScalable Documentation

> **SimplyScalable** is a reusable application platform for building intelligent desktop and web applications.
>
> It provides shared infrastructure, UI components, workspace management, and architectural patterns that can be reused across multiple products.
>
> **InterviewAssistant** is the first product built on the SimplyScalable platform and serves as the platform's reference implementation.

---

# Platform Projects

| Project | Purpose |
|----------|---------|
| **SimplyScalable.Core** | Shared models, contracts, abstractions, and cross-platform services used throughout the platform. |
| **SimplyScalable.UI** | Reusable Blazor UI components and presentation building blocks shared by all products. |
| **SimplyScalable.Workspace** | Workspace, window, layout, and application state management for desktop applications. |
| **SimplyScalable.Workbench** | A lightweight host application used to develop, test, and demonstrate platform capabilities. |

---

# Documentation

## Architecture

Understand how the platform is designed.

- [Architecture Principles](architecture/principles.md)

---

## Migration

Platform evolution and extraction history.

- [Platform Consolidation (Phase 4)](migration/phase4-platform-consolidation.md)
- [Migration Roadmap](migration/Migration-Roadmap.md)

---

## Development

Developer guidance for contributors.

- Development Guide *(coming soon)*

---

## Architecture Decisions

Long-term architectural decisions and design records.

- Architecture Decision Records *(coming soon)*

---

# Reference Implementation

The platform is validated through a real product.

**InterviewAssistant**

InterviewAssistant demonstrates how SimplyScalable is intended to be used in production.

It serves as:

- the reference implementation
- the integration test bed
- the primary consumer of platform APIs

Product-specific documentation remains in the InterviewAssistant repository.

---

# Documentation Ownership

To avoid duplicated documentation:

| Documentation Type | Canonical Repository |
|--------------------|----------------------|
| Platform architecture | SimplyScalable |
| Platform migration | SimplyScalable |
| Shared infrastructure | SimplyScalable |
| Product architecture | InterviewAssistant |
| Product roadmap | InterviewAssistant |
| AI workflows | InterviewAssistant |

---

© SimplyScalable