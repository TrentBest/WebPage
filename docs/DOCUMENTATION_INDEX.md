# WebPage Documentation Index

> Documentation is engineering memory. It should teach the machine we have, the boundaries we are changing, and the proof behind both.

## Package ownership

- [PACKAGE_ECOSYSTEM.md](PACKAGE_ECOSYSTEM.md) — map each active capability to the Workshop package that owns it and identify WebPage-only responsibilities.
- [PROVING_GROUND_MIGRATION.md](PROVING_GROUND_MIGRATION.md) — explicit WebPage-to-package extraction contract, FSM_COS startup boundary, and branch consolidation rules.
- [WEBAPP_HOST_MIGRATION.md](WEBAPP_HOST_MIGRATION.md) — WebPage creation architecture, WebApp's browser-manifestation role, author → compose → preview direction, behavior-preservation gates, and release discipline.
- [WEBAPP_SHOWCASE_ORCHESTRATION.md](WEBAPP_SHOWCASE_ORCHESTRATION.md) — runtime manifest loading, FSM_COS composition, Experience-owned showcase artifacts, and GUI.SVG living-proof requirements.
- [EXPERIENCE_EXTRACTION_MAP.md](EXPERIENCE_EXTRACTION_MAP.md) — source-backed ownership map for moving showcase content, visitor journeys, and destination behavior out of WebPage without breaking current journeys.
- [WebPageLLM.md](WebPageLLM.md) — active runtime-host refactor handoff, Experience repository boundary, reset/switch/reload acceptance gates, and remaining implementation debt.
- [WEBPAGE_CINEMATIC_EXPERIENCE.md](WEBPAGE_CINEMATIC_EXPERIENCE.md) — WebPage's Gateway/Hypervisor identity, five-beat cinematic opening, visitor controls, evidence semantics, StoryBuilder coordination, and Pages publication gates.
- [integrations/GESTURES_RENDERER_WEBPAGELLM_HANDOFF.md](integrations/GESTURES_RENDERER_WEBPAGELLM_HANDOFF.md) — truthful host integration plan for Gesture evaluation, Renderer constraints, and evidence boundaries.

## Cross-repository coordination

- [PhysicsLLM.md](coordination/PhysicsLLM.md) — Physics replay, contact/impact/acoustics, and the current host boundary.
- [PhysicsCastlesLLM.md](coordination/PhysicsCastlesLLM.md) — Castle Siege destination, authored-scene slice, and Physics capability gates.
- [RendererLLM.md](coordination/RendererLLM.md) — frame contract, Renderer integration blocker, shared city snapshot, and evidence gates.
- [VisualizeLLM.md](coordination/VisualizeLLM.md) — GUI.SVG source-backed output, deterministic fixtures, and honest CPU/GPU metrics.

## Start here

- [Workshop Ecosystem Story](WORKSHOP_ECOSYSTEM_STORY.md) — shared public pitch, visitor entry points, repository responsibilities, proof ladder, and claim boundaries.
- [Holiday Sudoku Showcase](WEBPAGE_HOLIDAY_SUDOKU_SHOWCASE.md) — first featured Experience, Experiences/WebPage ownership, static host integration, exact-source provenance, and browser verification.
- [Diegetic WYSIWYG and Living Documentation](DIEGETIC_WYSIWYG_AND_LIVING_DOCUMENTATION.md) — how source-backed visuals, GUI.SVG, authoring, preview, provenance, and evidence fit together.
- [Singularity Studios Production Model](SINGULARITY_STUDIOS_PRODUCTION_MODEL.md) — reusable studio, giant indoor stages, set/prop libraries, camera and rig data, shot/take workflow, and proof obligations.
- [Singularity Studios / Sound & Acoustics handoff](integrations/SINGULARITY_STUDIOS_SFX_WEBPAGELLM.md) — physical sound causality, audio provenance, and the first bounded acoustic experience.
- [Workshop Welcome Floorplan](WORKSHOP_FLOORPLAN_EXPERIENCE.md) — interactive blueprint, room discovery, optional voice, future MicroBundle facilities, and SFX/Physics boundaries.
- [Singularity Laboratory Stations](SINGULARITY_LABORATORY_STATIONS.md) — station catalogue, evidence/maturity rules, MicroBundle experiment prescription, sandbox workflow, and the Laboratory-versus-Forge boundary.
- [Brave1 Public Demonstration](BRAVE1_PUBLIC_DEMONSTRATION.md) — the public-facing MVP story, claim boundaries, and pre-submission deployment checklist.
- [Singularity City Experience](SINGULARITY_CITY_EXPERIENCE.md) — spatial-world source foundations, Digitens, MicroBundle/provider boundaries, multiple renderers, and the editable city direction with explicit current/future claim boundaries.
- [Singularity City Living World](SINGULARITY_CITY_LIVING_WORLD.md) — the current Digitens and City Lab slice, its honest limits, and the next integration seams.
- [Singularity City Soccer Arena](integrations/SINGULARITY_CITY_SOCCER_ARENA.md) — future integration plan for the civic venue, Soccer MicroBundle, Gestures, and explicit evidence boundaries.
- [Experience Catalog](EXPERIENCE_CATALOG.md) — the host’s available experiences and their current maturity boundaries.
- [GUI.SVG connected-points sample](../TheSingularityWorkshop/wwwroot/Visualize/07-gui-svg-connected-points.svg) — animated SVG evidence of a connected point route manifested through GUI.SVG.
- [Demonstrations](DEMONSTRATIONS.md) — manifest-backed proofs, launch modes, evidence, and limitations.
- [Gestures & Movement Lab](../TheSingularityWorkshop/Pages/Gestures.razor) — browser learning surface for the engine-neutral CPU reference, its current maturity, and the unimplemented rig/Renderer handoff.

| Order | Document | Purpose |
|---:|---|---|
| 1 | ../README.md | Public purpose and architectural orientation |
| 2 | LEARNING_PATH.md | Visitor and developer curriculum |
| 3 | REPOSITORY_MAP.md | Source-tree ownership and dependency direction |
| 4 | WORKSHOP_RUNTIME_ARCHITECTURE.md | Runtime ownership and host boundary |
| 5 | FSM_COS_USAGE.md | Concrete WebPage → FSM_COS integration |
| 6 | EXPERIENCE_THEORY.md | Experience vocabulary and composition model |
| 7 | MICROBUNDLE_ARBITRATION_MAP.md | Loading and arbitration flow |
| 8 | WORKSHOP_OPENING_EXPERIENCE.md | Browser perception/startup contract |
| 9 | DEEP_DIVE_PROVIDER_ARCHITECTURE.md | WebPage-only educational provider boundary |
| 10 | CURRENT_VERTICAL_SLICE.md | Active implementation and proof obligations |
| 11 | PROVING_GROUND_MIGRATION.md | Extraction plan and architecture ownership contract |
| 12 | WEBAPP_HOST_MIGRATION.md | WebPage creation, WebApp relationship, and acceptance gates |
| 13 | WEBAPP_SHOWCASE_ORCHESTRATION.md | Manifest orchestration, Experience-owned artifacts, runtime composition, and living visual evidence |
| 14 | WebPageLLM.md | Runtime host refactor handoff and reset/switch/reload contract |
| 15 | integrations/GESTURES_RENDERER_WEBPAGELLM_HANDOFF.md | Gesture/Renderer integration contract and claim limits |
| 16 | DOCUMENTATION_STANDARD.md | How WebPage applies the Workshop documentation rules |

## Read architecture as a chain

~~~text
WHAT DOES THE VISITOR SEE?
          ↓
WHAT EXPERIENCE IS RUNNING?
          ↓
WHICH MICROBUNDLES ARE REQUESTED?
          ↓
WHAT DEPENDENCIES DOES FSM_COS RESOLVE?
          ↓
WHAT DOES RuntimeAssembly CONTAIN?
          ↓
WHAT DOES WEBPAGE PRESENT?
          ↓
WHAT PROVES THE CLAIM?
~~~

Do not infer ownership from the file that happens to render something.

## Current / Direction / Future

Every authoritative document must separate:

- Current — code or behavior that exists now.
- Direction — architecture actively being implemented.
- Future — not part of the current contract.

Historical experiments belong in history or their owning repository, not in current architecture claims.

## Package boundary

WebPage documentation should explain how the host consumes a package.

The package repository should explain the package's canonical API and theory.

This repository should link to FSM_API, FSM_COS, MicroBundleDomain, GUI packages, and other Workshop packages instead of copying their manuals.

## Maintenance rule

When code changes ownership or behavior, update the smallest authoritative set of documents that describes that contract.

If two documents disagree, reconcile them. Do not preserve contradictory architecture because both documents are old.

*The documentation should let the machine explain itself.*

## Living GUI coverage

- [Living GUI Coverage](LIVING_GUI_COVERAGE.md) — per-document rollout ledger showing which guides have the shared lens and which still need subject-specific visual/evidence review.
- [Living GUI documentation lens](assets/living-gui-documentation-lens.svg) — shared visual grammar for tracing a claim from question through theory and implementation to visible manifestation and proof. This is an animated architecture illustration, not runtime telemetry.
- [Diegetic WYSIWYG and Living Documentation](DIEGETIC_WYSIWYG_AND_LIVING_DOCUMENTATION.md) — subject-specific standard for GUI.SVG, source-backed views, provenance, authoring, preview, and evidence.
- [GUI.SVG connected-points sample](../TheSingularityWorkshop/wwwroot/Visualize/07-gui-svg-connected-points.svg) — a real GUI.SVG sample to compare with the illustrative lens.

The shared lens is the common entry point; each guide remains responsible for a subject-specific view and for clearly distinguishing current behavior from illustrations and proposals.
