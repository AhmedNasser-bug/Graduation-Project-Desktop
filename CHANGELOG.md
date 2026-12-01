# Changelog

All notable changes to the NephroEdge Clinic Workstation Desktop (`Graduation-Project-Desktop`) are documented in this file.

## [0.2.3.0] - 2026-12-01

### Added
- Repo-owned design system documentation (`DESIGN.md`) codifying typography, surface hierarchy, semantic safety colors, and progressive-disclosure rules across the desktop workstation.
- Built-in zero-training **4-Step Guided Tutorial** (`FirstRunTutorialBanner.axaml`, `TutorialCoachViewModel.cs`) that auto-launches on an empty clinic workspace and walks clinicians step-by-step from Patient Intake through Lab Analysis, Machine Settings, and Prescribe & ML Risk.
- Dedicated single-responsibility task views and view models for the streamlined 4-step workflow: `PatientIntakeView`, `PatientIntakeViewModel`, `MachineSettingsView`, `PrescribeRiskView`, and `DrugOptionItem`.
- Deterministic `FirstRunTutorialTests` suite verifying empty-workspace startup (0 pre-seeded Mendeley rows by default), end-to-end 4-step SQLite persistence, live Potassium `6.5 mmol/L` panic flagging, Enoxaparin `CrCl 10` contraindication blocking, collapsed-by-default on-demand clinical explanations, optional `NEPHROEDGE_TUTORIAL_SHOTS_DIR` visual capture, and cross-viewport (`1366x820`, `1024x700`) render integrity.

### Changed
- Streamlined `MainWindow.axaml`, `WorkspaceTab.cs`, `StickyPatientBanner.axaml`, `AnalyticsView.axaml`, `MedTechTheme.axaml`, `MainWindowViewModel.cs`, and `SafetyRxWorkbenchViewModel.cs` per the Refactoring UI audit: reduced visual chrome, elevated typographic hierarchy, removed upfront demo-seed clutter on fresh startup, and made ML clinical explanations strictly on-demand.
- Updated `NephroEdge.Desktop.HeadlessTests/Program.cs` so the default test runner (`setup.ps1`, `setup.sh`, `Dockerfile`) runs `FirstRunTutorialTests` and gates the deprecated pre-v0.2.3.0 `ShiftGridView` layout audit behind `--legacy-ux-audit`.

## [0.2.2.0] - 2026-11-15

### Added
- Animated multi-screen walkthrough GIF (`docs/media/nephroguard-desktop-walkthrough.gif`) and full-resolution screenshots (`docs/media/*.png`) pinned at the top of `README.md`.
- Bundled `Tests_Unit/Test_Data/7kmtsmsgfw-1/dataset_11.csv.zip` automatically into `NephroEdge.Desktop.csproj` build/publish outputs so standalone Windows `.zip` releases initialize SQLite WAL stores without requiring a sibling `backend/` checkout.
- Portable self-contained Windows `x64` binary package (`NephroGuard-Desktop-v0.2.2.0-win-x64.zip`) published to GitHub Releases (`v0.2.2.0`).

## [0.2.1.0] - 2026-11-15

### Added
- One-command repeatable workstation setup scripts (`setup.ps1`, `setup.sh`) with automatic sibling `xByteA/Graduation-Project-Backend` (`feat/analytics-sync-refactor`) provisioning, `-VerifyOnly`/`--verify-only`, `-SkipTests`/`--skip-tests`, and `-BackendDir` overrides.
- Reproducible container verification suite (`Dockerfile`, `docker-compose.yml`, `.dockerignore`) targeting `mcr.microsoft.com/dotnet/sdk:9.0` with Avalonia Headless + Skia (`-Docker` / `--docker`).

### Changed
- Updated `README.md` with cross-platform quick-start instructions, verified public repository links (`Grad_project_landing`, `Graduation-Project-Mobile`), and direct pointers to `xByteA/Graduation-Project-Documentation` (`ADR-007`/`ADR-008`, `API_CONTRACTS_V1.md`).
- Updated `TODOS.md` remote visibility note (`PUBLIC` under `AhmedNasser-bug`).

## [0.2.0.0] - 2026-11-13

### Added
- Launch the clinical workstation as an Avalonia UI (`.NET 9`) desktop app (`NephroEdge.Desktop`) bound directly in-process via Scoped DI to `Services_Unit` and `Persistence_Unit`, complete with a standalone `NephroEdge.Desktop.slnx` solution and `.gitignore`.
- Keep patient context anchored across all four tabs with the single-row IPSG.1 `StickyPatientBanner` (avatar initials, dual patient identifiers, mutual-exclusion `HBV+` isolation badge, dry weight, access, bed, and `PatientSwitcherComboBox`).
- Triage active beds in `ShiftGridView` with clickable semantic filter chips (`All Beds`, `High Alarms`, `Warnings`, `Pending Ack`, `HBV+`), inline patient search, shift selector (`1–4`), IEC 60601-1-8 alarm color/shape badges, and whole-card tap navigation.
- Track longitudinal lab and adequacy trends in `AnalyticsView` with interactive hover tooltips, Potassium/Hemoglobin panic indicators, `5`/`10`/`20`-session toggles, and collapsible drawers for manual lab entry, logarithmic Daugirdas II `spKt/V` calculation, and dry-weight logs.
- Author dry-weight changes and dialysis prescriptions above the fold on `1366x768` and `1366x820` displays in `SafetyRxWorkbenchView` with ECRI zero-autopopulate safety defaults, opt-in standard templates, expandable ADE medication checks, FDA Criterion 4 explainability, and HL7 FHIR R4 bundle preview/export.
- Review and resolve bedside `409` order conflicts in `SyncMonitorView` with mandatory clinician rationale guardrails while keeping `:5050` USB ADB / Clinic Wi-Fi LAN diagnostics and outbox logs collapsed inside `TechnicalSyncExpander`.
- Automatically detect and reseed stale or duplicate-patient SQLite caches (`%#%` suffix rows, fewer than 12 distinct shift patients, or legacy schema errors) on startup via `ClinicWorkspaceBootstrap.NeedsFreshMendeleySeed`.
- Verify all four workstation screens, clinical safety invariants, interactive tooltips, and cross-screen geometry across `1024x700`, `1366x768`, `1366x820`, and `1920x1080` with `NephroEdge.Desktop.HeadlessTests` (`41/41` checks passing and configurable `NEPHROEDGE_SCREENSHOT_DIR` capture output).
