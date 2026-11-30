# RETIAMM modernization plan

This repository was originally built as a classic .NET Framework 4.0 WPF solution. A full in-place migration to .NET 9 is a substantial engineering effort, but it can be done safely by following a staged plan.

## Target baseline

- .NET SDK: 9.0.316
- Language version: C# 13
- Platform: Windows desktop targeting with `net9.0-windows`
- Architecture: modular monolith with vertical slice feature folders

## Recommended migration stages

### 1. Stabilize the solution baseline

- Add a single root `global.json` and shared build props.
- Normalize compiler settings (`LangVersion`, `Nullable`, `ImplicitUsings`).
- Keep stable build/test pipelines before converting project files.

### 2. Convert projects incrementally

- Start with the lowest-risk libraries: `RETIAMM.Contracts`, `RETIAMM.Common`, `RETIAMM.Comm`, `RETIAMM.BL`.
- Move to SDK-style projects one-by-one.
- Replace legacy `.csproj` patterns with `Sdk="Microsoft.NET.Sdk"` and explicit package references.
- Keep Windows-specific dependencies enabled for WPF and WinForms projects.

### 3. Apply modular monolith boundaries

Organize the code by feature and capability rather than by technical folder alone:

- `Features/Device/` for device lifecycle feature slices
- `Features/Communication/` for communication orchestration
- `Features/Diagnostics/` for diagnostics and read operations
- `Features/BatteryChange/` for battery procedures
- `Features/Installation/` for installation flows

The existing task classes are the right seam for this evolution because each task already represents a vertical slice of behavior.

### 4. Replace cross-cutting technical coupling

- Centralize logging and diagnostics in dedicated application services.
- Move sequence orchestration into feature-level handlers or commands.
- Use small DTOs and interfaces at module boundaries instead of reaching across large object graphs.
- Preserve domain logic in the feature slice, not in base task classes.

### 5. Improve code quality with modern C# patterns

- Prefer `required` members and immutable DTOs where appropriate.
- Use `record` types for messages, requests, and results.
- Use `switch` expressions and collection expressions.
- Replace ad-hoc validation with explicit guard clauses.
- Keep async boundaries explicit and avoid `async void`.

## Practical refactor direction for this repository

The existing `*ActivityTask` classes are already close to a vertical-slice abstraction. The best next step is to keep each task as a feature coordinator while moving protocol details into dedicated strategy classes or service interfaces.

Recommended direction:

- `Task` = orchestration entry point
- `Strategy`/`Handler` = protocol-specific steps
- `Result` = explicit outcome model
- `Mapper` = device-model translation layer

This reduces the current “god-task” pattern and makes each feature slice easier to test independently.

## Current status

The repository still contains legacy .NET Framework 4.0 project files and old-style MSBuild declarations. A full one-shot conversion is not safe without a staged build/test pipeline. The files added at the root of the solution establish the target baseline for the next conversion step.
