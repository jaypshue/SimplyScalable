# Phase 4 — Platform Consolidation

Purpose
-------
Finish the current extraction by consolidating platform ownership, eliminating temporary compatibility shims, removing duplicated platform-owned DTOs where ownership is clear, resolving ambiguous models (evaluate SessionStatus, TranscriptMessage, etc.), and completing SimplyScalable.Workspace ownership for desktop workspace capabilities.

Approach
--------
Consolidate platform ownership by removing temporary migration artifacts. Each step must:

- Preserve runtime behavior.
- Leave the solution buildable after each change.
- Eliminate temporary compatibility code where ownership is now established.
- Reduce duplicate implementations for platform-owned types.
- Simplify dependency direction (products → platform).

Use migration mechanics (forwarding shims, aliases, adapters) only when necessary and remove them as soon as practical.

Success criteria
----------------
Phase 4 is complete when:

- Workspace capabilities have a single canonical owner (SimplyScalable.Workspace).
- Temporary migration shims have been minimized or removed.
- Platform-owned DTOs have a single implementation.
- Dependency direction is simplified (product → platform).
- Runtime behavior remains unchanged.
- The solution builds cleanly.

Plan steps (atomic and reviewable)
---------------------------------
1. Verify canonical ownership of Workspace capabilities
   - Confirm SimplyScalable.Workspace is the canonical owner for desktop workspace capabilities (window placement, persistence, desktop utilities).
   - Locate any existing Workspace utilities and note duplicates.

2. Complete Workspace extraction where ownership is established
   - Add or verify canonical implementations in SimplyScalable.Workspace for confirmed capabilities.

3. Evaluate ambiguous platform models
   - Examine candidates (SessionStatus, TranscriptMessage, others) and decide ownership per the platform rule: only move domain-neutral types to platform.
   - Record ownership decisions in repo documentation.

4. Remove temporary compatibility shims where ownership is complete
   - For types with confirmed platform ownership, remove temporary aliases/adapters in product projects and reference the canonical type.

5. Eliminate remaining duplicate platform-owned DTOs
   - Replace desktop/local copies with direct references to core models (or small, temporary adapters) one consumer at a time.

6. Simplify dependency direction
   - Ensure product projects depend on platform projects only; remove any accidental platform→product references.

7. Build, validate, and verify runtime behavior
   - Run full solution build, run manual smoke tests (window placement, SignalR flows, primary product scenarios).
   - Remove remaining temporary code and add short ownership notes to docs/README explaining canonical owners.

Notes
-----
- Do not move interview-specific domain models (InterviewQuestionAnalysis, InterviewStatus, TranscriptProcessingResult) into the platform.
- If a model is judged platform-neutral, prefer a small, explicit migration with one consumer updated at a time.
- Keep package and dependency updates minimal during this phase unless required to resolve build issues.

When ready, say "start" and Phase 4 Step 1 verification will begin.
