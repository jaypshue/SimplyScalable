# 🎯 SimplyScalable Migration Roadmap

## Vision

SimplyScalable is a workflow copilot platform.

Its purpose is to provide reusable capabilities for AI-powered assistants that understand workflows, maintain context, manage conversations, coordinate AI providers, and expose common infrastructure.

InterviewAssistant is the first implementation of the platform—not its definition.

---

# Guiding Principles

## Platform Ownership

A capability belongs in SimplyScalable because it represents reusable platform functionality—not because another product might someday use it.

## Extract Before Generalize

Move proven implementations first.

Generalize only after multiple consumers demonstrate the need.

## Single Owner

Every capability has exactly one canonical implementation.

Avoid duplicate implementations.

Forwarding shims are acceptable only as temporary migration tools.

## Incremental Migration

Every step must:

- Build successfully
- Preserve behavior
- Reduce architectural coupling
- Be independently reviewable
- Leave the solution in a releasable state

---

# Success Criteria

The migration is complete when:

- SimplyScalable owns every reusable capability.
- InterviewAssistant contains only interview-specific logic.
- Every platform capability has a single owner.
- No duplicate implementations exist.
- Future assistants can be created without duplicating infrastructure.

---

# Platform Architecture

## SimplyScalable.Core

Owns reusable platform capabilities.

Examples:

- AI infrastructure
- Conversation infrastructure
- Context infrastructure
- Session infrastructure
- Configuration
- Logging
- Serialization
- HTTP infrastructure
- SignalR infrastructure
- Shared models
- Common interfaces

---

## SimplyScalable.UI

Owns reusable presentation capabilities.

Examples:

- Themes
- Shared Blazor components
- Shared CSS
- Dialogs
- Layout
- Reusable controls

---

## SimplyScalable.Workspace

Owns workspace capabilities.

Examples:

- Window placement
- Workspace persistence
- Workspace discovery
- CURRENT_STATE.md
- Workspace state

---

## InterviewAssistant

Owns only interview-specific functionality.

Examples:

- Interview orchestration
- Resume matching
- Question classification
- Interview prompts
- Interview analysis
- Candidate profiling

---

# Migration Strategy

The migration proceeds from the lowest architectural layer upward.

Build the platform first.

Move products onto the platform second.

Generalize only after ownership has been established.

---

# Migration Phases

## ✅ Phase 1 — Platform Foundation (Completed)

Completed:

- Platform projects established
- Project references created
- Build validated

---

## ✅ Phase 2 — Workspace Foundation (Completed)

Completed:

- WindowPlacementManager extracted
- SimplyScalable.Workspace established as canonical owner
- Desktop implementation replaced with forwarding shim
- Duplicate implementation removed
- Build validated

---

## Phase 3 — Core Infrastructure

Establish SimplyScalable.Core as the architectural center.

Candidate extractions:

- Configuration
- Logging
- Shared interfaces
- Shared models
- HTTP infrastructure
- SignalR infrastructure

Goal:

Strengthen the platform before expanding presentation capabilities.

---

## Phase 4 — Shared UI

Extract reusable UI resources.

Candidate extractions:

- ModernTheme.xaml
- Shared styles
- Shared controls
- Common dialogs
- Shared layouts

No business logic.

---

## Phase 5 — Conversation Platform

Extract reusable conversation capabilities.

Candidate extractions:

- TranscriptService
- TranscriptMessage
- Session lifecycle
- Conversation storage

Maintain existing behavior.

Do not rename or generalize unless multiple consumers require it.

---

## Phase 6 — AI Platform

Extract reusable AI capabilities.

Examples:

- AI provider infrastructure
- AI client plumbing
- Model configuration
- Prompt execution infrastructure

Remain in InterviewAssistant:

- Prompt templates
- Interview analysis
- Interview-specific prompts

---

## Phase 7 — Product Integration

Update InterviewAssistant to consume platform services.

Replace direct implementations with platform dependencies.

Remove temporary forwarding shims.

Validate runtime behavior.

---

## Phase 8 — Cleanup

Remove obsolete code.

Remove temporary adapters.

Verify dependencies.

Run complete test suite.

Confirm architectural boundaries.

---

## Phase 9 — Selective Generalization

Only after multiple products exist.

Possible future work:

- Generic interfaces
- Generic models
- Shared workflows
- Common abstractions

Generalization is not a migration goal.

It is a future architectural refinement.

---

# Architectural Rules

## Do

- Extract before generalizing.
- Move concrete implementations.
- Keep one canonical owner.
- Preserve behavior.
- Keep each migration step small.
- Validate every step.

## Do Not

- Duplicate implementations.
- Introduce speculative abstractions.
- Rename classes without architectural benefit.
- Perform unrelated modernization.
- Mix business logic into platform projects.
- Continue to the next step without review.

---

# Risks

Monitor after every migration step:

- Namespace changes
- Dependency changes
- DI registration changes
- SignalR compatibility
- Runtime behavior
- Build stability

---

# Progress

Current Phase:

**Phase 3 — Core Infrastructure**

Completed:

- ✅ Platform Foundation
- ✅ Workspace Foundation

Remaining:

- ⏳ Core Infrastructure
- ⏳ Shared UI
- ⏳ Conversation Platform
- ⏳ AI Platform
- ⏳ Product Integration
- ⏳ Cleanup
- ⏳ Selective Generalization

Progress:

```text
██░░░░░░░░ 20%
```

---

# Definition of Done

The migration is complete when:

- SimplyScalable owns all reusable capabilities.
- InterviewAssistant contains only interview-specific behavior.
- Every platform capability has exactly one implementation.
- The platform builds independently.
- Products depend on SimplyScalable instead of duplicating infrastructure.
- A second assistant (ArtAssistant, SalesAssistant, or another product) can be created using the platform with minimal new infrastructure.

---

_Last Updated: 2026-07-27_