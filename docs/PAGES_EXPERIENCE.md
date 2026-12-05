# WebPage GitHub Pages experience

**Purpose:** publish the actual WebPage Blazor WebAssembly host as a static GitHub Pages artifact. This is not a second HTML mockup or a separate marketing site: the published application is the existing manifest-driven Workshop browser host.

## Ownership and boundaries

- **WebPage** owns manifest retrieval/parsing, browser-host composition requests, navigation/chrome, browser adapters, and presentation.
- **FSM_API** owns finite-state semantics and lifecycle execution.
- **FSM_COS** owns dependency closure, loading, arbitration, convergence, and RuntimeAssembly composition.
- **MicroBundleDomain** owns the canonical MicroBundle contract.
- **GUI** owns reusable semantic presentation components.
- **Experiences** owns runnable Experience definitions and content.
- **CiAi** owns the reusable Pages artifact deployment boundary and repository-contract validation.

A Pages link is navigation, not proof of a runtime integration. The site must not imply that every linked repository, provider, GPU path, or proposed Experience is currently composed or executable.

## Build and publication path

1. Pushes and pull requests targeting `development` run the solution tests and publish the Blazor WebAssembly project.
2. The workflow copies the actual published `wwwroot` into the Pages artifact, applies the repository subpath base URL, and creates a GitHub Pages `404.html` fallback.
3. The workflow embeds `build.json` with the exact source ref/SHA and Actions run identity. A compact provenance hatch in the published host links to that run and the CiAi declarations.
4. The artifact is validated and uploaded. Pull requests and ordinary pushes do not deploy.
5. Publication requires a manual `workflow_dispatch` on `development` with `deploy=true`; the deploy job calls CiAi's reusable workflow pinned to `1f47f5b2a3e806ba0ab70fcc2d5ca53e48bdabdf`.

The workflow's successful artifact build proves that the static WebAssembly payload was assembled and validated. It does not prove that GitHub Pages settings are enabled, that the deployment succeeded, or that every host capability works.

## CiAi declarations

`.ciai/repository.json` records the package dependencies actually declared in the default NuGet build configuration and the pinned CiAi build/deployment relationship. Optional repository-source project references used for local development are not misrepresented as the default package dependency graph.

`.ciai/progress.json` declares weighted workstreams but deliberately leaves completion unassessed until exact evidence is reviewed. No percentage is inferred from documentation volume or the presence of a Pages workflow.

## Local verification

From the repository root:

```sh
dotnet test WebPage.sln --configuration Release
dotnet publish TheSingularityWorkshop/TheSingularityWorkshop.csproj --configuration Release
```

The GitHub Pages workflow performs the same solution test and publishes the real Blazor WebAssembly application with the `/WebPage/` base path. The GitHub Pages route remains unverified until a separately authorized deployment succeeds and the live route is inspected.
