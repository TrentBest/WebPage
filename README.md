![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# ✳️ 00 — The Singularity Workshop: WebPage

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![FSM_API](https://img.shields.io/badge/FSM_API-1.0.13-00A98F?style=flat-square)](https://github.com/TrentBest/FSM_API)
[![Tests](https://img.shields.io/badge/tests-GitHub%20Actions-f39c12?style=flat-square&logo=githubactions&logoColor=white)](https://github.com/TrentBest/WebPage/actions) [![Pages artifact](https://img.shields.io/github/actions/workflow/status/TrentBest/WebPage/pages.yml?branch=development&style=flat-square&logo=githubactions&label=Pages%20artifact)](https://github.com/TrentBest/WebPage/actions/workflows/pages.yml)
[![Code Coverage](https://codecov.io/gh/TrentBest/WebPage/graph/badge.svg)](https://codecov.io/gh/TrentBest/WebPage)

![The WebPage opening journey: gateway, moniker, and manifest-driven hub](docs/assets/webpage-opening-journey.svg)

![Living GUI documentation lens: question, model, implementation, visible manifestation, and proof](https://raw.githubusercontent.com/TrentBest/WebPage/development/docs/assets/living-gui-documentation-lens.svg)

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/WebPage/actions/workflows/sith-policy.yml)

**GitHub Pages artifact:** the actual Blazor WebAssembly host is built and validated through the [governed Pages workflow](.github/workflows/pages.yml). Pull requests validate but do not publish. A push to `development` automatically publishes after the build and CiAi repository-contract gates pass; a manual dispatch publishes only when `deploy=true` is supplied. See the [Pages experience contract](docs/PAGES_EXPERIENCE.md). A successful deployment action proves publication completed, not that the live experience has been browser-inspected.
**Pages Publication Observatory:** the candidate artifact includes [Launch Control](TheSingularityWorkshop/wwwroot/launch-control/index.html), which exposes the exact source revision and staged-payload SHA-256 while keeping CiAi validation, owner authorization, deployment, and live-route observation as separate evidence gates.

> **Living GUI lens.** Trace this page’s claims to the responsible source, a visible manifestation where one exists, and executable evidence. This animated loop is an orientation illustration—not live runtime telemetry. The page must label implemented, illustrated, proposed, and unverified claims honestly.


> **The page opens the door. The Experience gives you somewhere to stand. The machinery lets you look underneath it.**

**[Gallery](docs/GALLERY.md)** — Singularity Universe, Singularity City, and their deeper implementation guides

WebPage is the browser host, public learning surface, and proving ground for [The Singularity Workshop](https://github.com/TrentBest). It lets people witness Workshop behavior in a browser, then follow the evidence into the code and theory.

```mermaid
flowchart TD
    M[Host manifest + configuration] --> C[FSM_COS]
    C --> R[RuntimeAssembly]
    R --> H[WebPage host]
    H --> P[Browser presentation]
    P --> V[Visible Experience]
    A[FSM_API] --> E[Stateful behavior]
    E --> C
```

*The intended boundary: describe the Experience in data, compose its capabilities, then let the host present the result.*

## 🟦 01 — The problem, and our response

A browser demo can easily become a second application framework: hard-coded experiences, duplicated lifecycle rules, and explanations that drift away from the running software.

WebPage is meant to prove the Workshop's reusable technology—not absorb it. The host loads its manifest and configuration, asks FSM_COS to compose the declared capabilities, and presents the result. Reusable behavior belongs in the package that owns it; browser-specific presentation belongs here.

**The guiding rule: manifest and configuration describe the request; FSM_COS composes; WebPage manifests the result.**

The first featured playable Experience is [Holiday Sudoku](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/development/docs/site/sudoku). WebPage stages the Experiences Observatory into its own Pages artifact at `/experiences/observatory/`, with the puzzle at `/experiences/observatory/sudoku/`. The companion `/experiences/observatory/sudoku/domain/` route is a Blazor Domain Lab that consumes the Experiences-owned C# LogicPuzzles project and presents a deterministic puzzle variant, explainable one-step deductions, and immutable history. The main playable browser board remains a separate JavaScript presentation prototype; the two are not yet one shared session. Experiences owns puzzle rules and deduction semantics; WebPage owns the adapter, host route, and visitor path. The artifact records the exact Experiences source revision. The nested WebPage route is published only when WebPage's own Pages workflow successfully deploys an artifact containing this source.

## 🟣 02 — How to read this repository

The Workshop's repositories explain different responsibilities. This README is the front door—not a compressed copy of every manual.

- **WebPage** explains the browser-host boundary and provides a visible integration proving ground.
- **FSM_COS** explains composition, dependency closure, arbitration, and the RuntimeAssembly handoff.
- **FSM_API** explains deterministic state-machine semantics and primitives.
- **FSM_Execution** owns reusable workflow execution, lifecycle, and outcomes; WebPage's integration remains a migration task.
- **MicroBundleDomain** owns the canonical MicroBundle contract.
- Other packages document their own domains; WebPage links to their authoritative explanations instead of redefining them.

The shared [FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md) defines the Workshop README journey. This repository applies it to a browser host. Deeper explanations belong in the focused guides linked in section 05. The [Demonstrations guide](docs/DEMONSTRATIONS.md) records the gallery's discovery path, evidence limits, and extension rules.

## 🩵 03 — The problem and solution in depth

### One request, one composition boundary

```text
host manifest + configuration
            |
            v
      WebPage host
            |
            | requests declared roots
            v
          FSM_COS
            |
            | resolves dependencies, loads, arbitrates
            v
      RuntimeAssembly
            |
            v
     WebPage presentation
            |
            v
      browser Experience
```

Think of the manifest as the itinerary, FSM_COS as the assembly crew, and WebPage as the place where the assembled result is encountered. The analogy has a limit: FSM_COS performs a concrete, tested composition operation; it is not a person making subjective choices.

| Responsibility | Owner |
|---|---|
| State-machine semantics and primitives | [FSM_API](https://github.com/TrentBest/FSM_API) |
| Workflow execution, lifecycle, and outcomes | [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution) |
| MicroBundle identity and contract | [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain) |
| Dependency closure, loading, arbitration, convergence, RuntimeAssembly | [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) |
| Artifact discovery or persistence, where configured | Repository/provider boundary |
| Browser chrome, routes, visual presentation, WebPage-only Deep Dive | WebPage |

A host may supply a catalog that knows how to resolve available MicroBundles. That does not make the host the owner of dependency traversal or arbitration. Nor should the host build a parallel lifecycle just because it currently bridges to older presentation code.

### Current, Direction, Future

- **Current:** the host reads `webpage-host.manifest.json`; the sample declares a Workshop Moniker startup presentation and Living GUI primary Experience. The primary composition is requested through FSM_COS.
- **Direction:** make the manifest and configuration the straightforward source of host composition, and have browser presentation consume the resulting runtime without duplicating FSM_COS responsibilities.
- **Current limitation:** browser manifestation still uses transitional WebPage `PageFSM` / `LivingGuiFsm` paths. The RuntimeAssembly is real composition evidence, but it is not yet the sole authority for all visible execution.
- **Future:** additional manifest-driven Experiences and richer hub content, added when their purpose and visitor journey are clear—not as a hard-coded catalogue of speculative features.

Old experiments are evidence, not automatic architecture. Preserve behavior with tests before removing a transitional implementation.

## 🟢 04 — See it in a minute

This is the shortest local path to the browser-host proof. It assumes the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) is installed.

```bash
git clone https://github.com/TrentBest/WebPage.git
cd WebPage
git switch development
git clone --branch development --single-branch https://github.com/TrentBest/TheSingularityWorkshop.Experiences.git ../ExperiencesSource
bash scripts/stage-experiences-site.sh
dotnet restore TheSingularityWorkshop/TheSingularityWorkshop.csproj -p:WorkshopUseExperiencesSources=true
dotnet run --project TheSingularityWorkshop/TheSingularityWorkshop.csproj -p:WorkshopUseExperiencesSources=true
```

Open the local URL printed by the ASP.NET Core host. The verified opening journey is **gateway → Workshop moniker → `WELCOME` hub**. The automated Chromium smoke test follows that same path in [GitHub Actions](https://github.com/TrentBest/WebPage/actions/workflows/dotnet-tests.yml); its screenshots are retained with the run's test-results artifact.

**What this proves:** the host starts, serves the .NET 10 Blazor WebAssembly bootstrap script, and the opening browser journey reaches the manifest-driven hub without page-level JavaScript errors. See the [successful browser-journey run](https://github.com/TrentBest/WebPage/actions/runs/45570618182) for the current verified checkpoint.

**What it does not prove:** that every visible behavior is already driven solely by RuntimeAssembly, that every manifest entry is dynamically interchangeable, or that a public deployment is available. Those remain explicit migration and release checks. For exact current startup roots and test obligations, see [Current Vertical Slice](docs/CURRENT_VERTICAL_SLICE.md).

## 🟪 05 — Documentation and theory

Choose the guide that answers your question; the README stays an orientation and map.

- [**Learning Path**](docs/LEARNING_PATH.md) — a visitor and developer route from witnessing the Experience to inspecting its proof.
- [**Workshop Ecosystem Story**](docs/WORKSHOP_ECOSYSTEM_STORY.md) — the shared public pitch, visitor entry points, repository roles, proof ladder, and honest claim boundaries.
- [**Repository Map**](docs/REPOSITORY_MAP.md) — where source responsibilities live and how dependencies should point.
- [**Ecosystem Showcase Architecture**](docs/ECOSYSTEM_SHOWCASE_ARCHITECTURE.md) — how WebPage consumes Singularity City and Singularity Laboratories while preserving domain ownership.
- [**Dependency Workflow**](docs/DEPENDENCY_WORKFLOW.md) — the package hierarchy and the planned source-versus-NuGet verification workflow.
- [**Current Vertical Slice**](docs/CURRENT_VERTICAL_SLICE.md) — the current manifest, startup sequence, known gap, and proof obligations.
- [**FSM_COS Usage**](docs/FSM_COS_USAGE.md) — how WebPage requests composition and consumes the RuntimeAssembly.
- [**Workshop Runtime Architecture**](docs/WORKSHOP_RUNTIME_ARCHITECTURE.md) — the boundary between runtime behavior and browser host.
- [**Experience Theory**](docs/EXPERIENCE_THEORY.md) — the Workshop meaning of an Experience and how it relates to composition.
- [**Package Ecosystem**](docs/PACKAGE_ECOSYSTEM.md) — package ownership and why each external dependency is present.
- [**Usage**](docs/USAGE.md) — local setup and the host's runtime shape.
- [**Brave1 Public Demonstration**](docs/BRAVE1_PUBLIC_DEMONSTRATION.md) — the public MVP story, claim boundaries, and pre-submission checks.
- [**Azure Blob Experience Delivery**](docs/AZURE_BLOB_EXPERIENCE_DELIVERY.md) — versioned artifact delivery, browser security, SVG evidence classes, and the unverified cloud-integration gate.
- [**Singularity City Composition Contract**](docs/SINGULARITY_CITY_MICROBUNDLE_COMPOSITION.md) — how city capabilities become a manifest-composed Experience in the single WebPage host.
- [**Zoomable City World**](docs/SINGULARITY_CITY_ZOOMABLE_WORLD_AND_EXPERIENCES.md) — shared city-to-room navigation, vehicles, Digitens, and renderer boundaries.
- [**Renderer Stress Campaign**](docs/integrations/RendererLLM.md) — measurable scene/LOD stress ladder and Renderer LLM handoff.
- [**Singularity Studios Production Model**](docs/SINGULARITY_STUDIOS_PRODUCTION_MODEL.md) — reusable sets, props, giant indoor stages, cameras, rigs, shots, and takes as versioned data.
- [**Singularity Studios / Sound & Acoustics**](docs/integrations/SINGULARITY_STUDIOS_SFX_WEBPAGELLM.md) — creator-studio integration brief, audio provenance, and evidence-backed physical acoustics.
- [**Visualize Stress Campaign**](docs/integrations/VisualizeLLM.md) — geometry-to-GPU workload, visualization invariants and Visualize LLM handoff.
- [**Documentation Index**](docs/DOCUMENTATION_INDEX.md) — the broader guide catalogue.
- [**Repository Catalog**](https://github.com/TrentBest/WebPage/blob/development/TheSingularityWorkshop/Pages/Repositories.razor) — source repositories grouped by capability.
- [**NuGet Package Catalog**](https://github.com/TrentBest/WebPage/blob/development/TheSingularityWorkshop/Pages/Packages.razor) — package links and explicit release-status boundaries.
- [**Documentation Standard**](docs/DOCUMENTATION_STANDARD.md) — how WebPage applies the shared Workshop documentation rules.

Canonical external documentation: [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS), [FSM_API](https://github.com/TrentBest/FSM_API), [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution), and [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain).

---

## Architecture in one minute

**The host is not the machinery.**

```text
Experience       = what is being composed
MicroBundle      = a focused capability
FSM_COS          = composition and RuntimeAssembly
FSM_API          = state-machine semantics and primitives
FSM_Execution    = workflow execution, lifecycle, and outcomes
WebPage          = browser host and presentation
```

When a capability becomes reusable, move its implementation and authoritative documentation to its owning package, prove the integration here, and remove duplication only after equivalent behavior is tested.

## Build and verify

```bash
dotnet restore TheSingularityWorkshop/TheSingularityWorkshop.csproj -p:WorkshopUseExperiencesSources=true
dotnet build TheSingularityWorkshop/TheSingularityWorkshop.csproj --no-restore -p:WorkshopUseExperiencesSources=true
dotnet test SingularityHub.Tests/SingularityHub.Tests.csproj -p:WorkshopUseExperiencesSources=true
dotnet test Experiences/LivingGuiExperience.Tests/LivingGuiExperience.Tests.csproj
dotnet test Experiences/PongExperience.Tests/PongExperience.Tests.csproj
```

These commands are the local build/test path; use [GitHub Actions](https://github.com/TrentBest/WebPage/actions) for the repository's CI result. A README command is not a substitute for checking the current CI status.

## Development and release discipline

- Exactly two long-lived branches are maintained: `development` and `master`.
- `development` is the active integration branch for current source, dependency integration, builds, tests, and documentation.
- `master` is the release-aligned branch and preserves the last published/released state; it is not the place for ongoing development work.
- Keep routine changes on `development`. Promotion to `master`, package publication, and external releases require separate governed actions.
- Do not publish NuGet packages or deploy a release without explicit approval.
- Architecture claims require tests or observable behavior. Visual claims require visual evidence; performance claims require measurements.
- Keep documentation aligned with the code, and distinguish current behavior from migration direction and future intent.

> **Can a visitor experience it, can a developer understand it, and can the architecture tell us who owns it?**

---

*This way leads to the Singularity.*

*Built by The Singularity Workshop.*


---

<p align="center">
  <a href="https://github.com/TrentBest/WebPage" aria-label="Visit The Singularity Workshop">
    <img src="https://raw.githubusercontent.com/TrentBest/WebPage/development/TheSingularityWorkshop/wwwroot/Images/TheSingularityWorkshopLivingAvatar.svg" alt="The Singularity Workshop living avatar — digital information spirals around its central eye" width="112" />
  </a><br />
  <strong>The Singularity Workshop</strong><br />
  <em>Forging Software for the Singularity.</em><br />
  <a href="https://github.com/TrentBest">GitHub</a> · <a href="https://github.com/TrentBest/WebPage">Workshop</a>
</p>
