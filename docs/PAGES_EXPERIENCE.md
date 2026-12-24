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
4. The artifact is validated and uploaded. Pull requests do not deploy.
5. A push to `development` automatically deploys after the `build` and `ciai-repository-contract` jobs succeed. A manual `workflow_dispatch` deploys only when `deploy=true` is supplied. The deploy job calls CiAi's reusable workflow pinned to `43497049b2fe00a025a0d9239881ca612aea1106`.

The workflow's successful artifact build proves that the static WebAssembly payload was assembled and validated. It does not prove that GitHub Pages settings are enabled, that the deployment succeeded, or that every host capability works.

## Pages Publication Observatory

The host exposes a dedicated **Pages Publication Observatory** at `/launch-control/index.html`, linked from the Workshop navigation and Ecosystem launchpad. It is a fixed-stage evidence instrument, not a generic deployment dashboard.

- It reads the exact `build.json` record embedded in the Pages artifact and displays the source ref/SHA, workflow run, artifact kind, and Experiences source revision.
- The Pages workflow computes `artifactPayloadSha256` over the sorted staged file paths and file bytes, excluding `build.json` itself because that record contains the digest. The scope is explicit in `artifactDigestScope`.
- The observatory links to the CiAi repository/progress declarations and the exact workflow run, but it does not independently claim the reusable CiAi contract job passed.
- Publication authorization is encoded in the workflow trigger: a `development` push is authorized for deployment; a manual dispatch requires `deploy=true`. Deployment and live-route observation remain separate gates. The artifact never represents a skipped deploy as a successful publication.
- The page reports the current browser origin as an observation of the page being served, not as proof of route parity or domain-wide health.

The local development host normally has no generated `build.json`; the observatory says so rather than inventing a source revision or artifact hash.

## Azure Static Web Apps — legacy publication path

The repository still contains the earlier Azure Static Web Apps workflow. It is separate from the GitHub Pages artifact path and currently has different publication conditions: pushes to `master` deploy the production site; development pushes whose commit message contains `[deploy-public]` publish through Azure's branch environment; and non-closed pull requests targeting `master` create or update Azure pull-request preview environments (the closed event removes that preview).

This is a **known governance inconsistency**, not a second recommended deployment path. The GitHub Pages workflow is the intended, repository-owned, free static-hosting path and deploys automatically from `development` after its validation gates pass. The Azure workflow has not yet been retired or gated, and its existing live endpoint must not be assumed to match the latest `development` source.

The existing Azure Static Web Apps endpoint is [lemon-ground-09f542010.1.azurestaticapps.net](https://lemon-ground-09f542010.1.azurestaticapps.net/). Treat this as the current hosted exhibit / legacy manifestation until the owner completes a live comparison. Identifying the URL is not a fresh runtime verification, and it does not make Azure the canonical route for future publication.

### Recommended migration sequence

1. Continue building and validating the actual Blazor WebAssembly host as the GitHub Pages artifact on `development`.
2. Push the validated candidate to `development`; the Pages workflow publishes automatically when its build and CiAi contract gates pass. Use manual dispatch only when an explicit one-off `deploy=true` authorization is intended; do not treat artifact upload as publication.
3. Inspect the published `https://trentbest.github.io/WebPage/` route in a real browser: initial gateway, manifest composition, WebAssembly and asset loading, navigation, deep-link refresh/404 behavior, responsive layout, and the core browser demonstrations.
4. Compare the live route with the currently served Azure experience. Confirm which URL is to become canonical before changing StoryBuilder's destination register.
5. Only after the Pages route is accepted, separately authorize the Azure workflow/resource retirement or an explicit rollback/preview-only policy. Do not remove credentials, alter Azure resources, or silently leave two automatic publication paths.

Until that sequence is completed, StoryBuilder should retain the Workshop front-door destination as **partial**, with no verified canonical public route. A successful artifact build is not a live deployment; a live deployment is not proof that every runtime feature works.

## Shared Jazz Hands signature

The assembled Blazor host carries the Workshop-wide **👐 JAZZ HANDS** signature. Its destination is StoryBuilder's declared [Pages URL](https://trentbest.github.io/StoryBuilder/), the narrative coordination front door—not the StoryBuilder source repository. This follows StoryBuilder's shared [Jazz Hands visual contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/JAZZ_HANDS_VISUAL_CONTRACT.md).

The Pages artifact validator checks both the visible signature and its exact destination. The marker is a navigation/identity convention, not evidence that the linked route is currently published or available, nor that any cross-repository runtime integration is live on this WebPage revision. Verify the destination independently before describing it as a live public route.

## CiAi declarations

`.ciai/repository.json` records the package dependencies actually declared in the default NuGet build configuration and the pinned CiAi build/deployment relationship. Optional repository-source project references used for local development are not misrepresented as the default package dependency graph.

`.ciai/progress.json` declares weighted workstreams but deliberately leaves completion unassessed until exact evidence is reviewed. No percentage is inferred from documentation volume or the presence of a Pages workflow.

## Local verification

From the repository root:

```sh
dotnet test WebPage.sln --configuration Release
dotnet publish TheSingularityWorkshop/TheSingularityWorkshop.csproj --configuration Release
```

The GitHub Pages workflow performs the same solution test and publishes the real Blazor WebAssembly application with the `/WebPage/` base path. A successful `development` deployment establishes publication; the live route remains unverified until it is inspected in a real browser.

## Native desktop host invitation

WebPage may offer desktop-class visitors an optional handoff to **AnyApp**, the Workshop's Windows desktop host. This is a host-discovery affordance, not a browser redirect or a device identity claim.

- Detect desktop capability locally and conservatively; do not infer it from viewport width alone.
- Treat the result only as a presentation hint. It must never authorize access or change security policy.
- Keep WebPage fully usable on every device. Hide the invitation on mobile/touch-first devices and when capability is unknown.
- Make the desktop invitation non-blocking, keyboard accessible, dismissible, and free of focus theft or forced motion.
- Never auto-download, auto-launch, or redirect the visitor.
- A download action may appear only after AnyApp has an owner-approved, verified installer/release artifact and a supported compatibility statement. The existence of the source repository or a successful build is not a distribution link.
- If no verified artifact exists, do not render a speculative link or broken CTA. AnyApp remains a Windows desktop proving ground until its packaging/distribution contract is established.

Implementation is tracked in [WebPage #142 — Offer the native AnyApp host to desktop visitors](https://github.com/TrentBest/WebPage/issues/142), coordinated with [WebPage #127 — the active manifest-composed host path](https://github.com/TrentBest/WebPage/issues/127). AnyApp owns packaging and launch compatibility; WebPage owns browser detection and the visitor invitation.

