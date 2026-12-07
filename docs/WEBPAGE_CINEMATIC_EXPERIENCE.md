# WebPage Cinematic Pages Experience

**Owner:** WebPage — host identity, technical truth, scene implementation, controls, and evidence  
**Narrative coordination:** StoryBuilder — shared beat grammar, continuity, and visitor handoff semantics  
**Status:** design/implementation contract; exact-head Pages artifact and deployment evidence remain separate gates

## Identity: the Workshop Gateway

WebPage is the browser gateway into The Singularity Workshop. Its visitor journey should feel like entering a living technical world, not opening a conventional product website.

The repository-specific instrument is the **Workshop Gateway / Experience Hypervisor**:

- **Gateway:** the first-contact threshold that introduces the visitor to the Workshop.
- **Hypervisor:** the browser host that selects and presents Experiences while delegating domain behavior and composition to their owners.
- **Atlas:** the navigable map of Workshop institutions, instruments, laboratories, and Experiences.
- **Evidence console:** the persistent route from a visible claim to its source revision, workflow, test, artifact, and limitations.

This is a presentation metaphor grounded in the WebPage host role. It does not claim that WebPage owns FSM semantics, MicroBundle dependency resolution, rendering backends, Physics outcomes, or every Experience shown in the Atlas.

## Shared opening grammar

Follow StoryBuilder's [Cinematic Pages Experience Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md), with WebPage-specific scenes:

| Beat | WebPage scene | Required visitor understanding |
|---|---|---|
| 1. Arrival | Approach the Workshop threshold; reveal the living moniker and Gateway identity | I am entering The Singularity Workshop |
| 2. Purpose | The Gateway opens into the browser-hosted Workshop | WebPage presents and navigates Experiences; it is not the owner of their domain logic |
| 3. Composition | Reveal the Hypervisor/Atlas and the relationship between host, Experience, MicroBundles, and FSM_COS | Capabilities are composed through their owning contracts, not duplicated in the host |
| 4. Proof | Expose the exact source revision, build/test evidence, Pages artifact provenance, and a real inspectable host behavior | Visitors can distinguish implemented, verified, illustrative, planned, and fictional framing |
| 5. Handoff | Invite the visitor to enter the Atlas, select an instrument, inspect evidence, or return to the Gateway | The opening hands control to exploration rather than trapping the visitor in a trailer |

The shared grammar is not shared footage or scenery. WebPage retains its own Gateway/Hypervisor identity.

## Current implementation anchors

The following are present in WebPage development source and should be preserved while improving the visitor journey:

- Blazor WebAssembly browser host and first-contact/Gateway sequence.
- Progressive navigation and the 13-destination Ecosystem Atlas.
- Forge entry/return behavior.
- Manifest-driven host composition through FSM_COS, including candidate composition before activation and an initial switch/reset path.
- A Pages workflow that publishes the actual WebAssembly host as a static artifact, adjusts the GitHub Pages base path, writes exact source/run provenance, and adds the Workshop cross-repository Jazz Hands link.
- .NET/browser tests and a separate repository-source integration workflow.

These anchors do not establish that every destination is dynamically Experience-backed or that repository-owned Experience artifacts are already loaded by the host.

## Required visitor controls and accessibility

- Provide an immediate **Skip / Explore now** action and a replay action.
- Keep the opening understandable without audio; narration and sound are optional enhancements.
- Do not begin audible playback without a user gesture.
- Provide visible mute/volume controls when audio is present.
- Respect reduced-motion preferences and provide a calm, equivalent path.
- Keep keyboard navigation, focus, pause, and exit behavior discoverable.
- Support narrow viewports without turning the opening into a scrolling document.
- Provide a persistent route to the evidence console and a clear return-to-Atlas/Gateway path.

## Evidence and claim contract

Every surfaced claim must carry one of these meanings:

- **Implemented:** present in the identified source revision.
- **Verified:** supported by a named successful test, workflow, benchmark, or reproducible observation at an exact revision.
- **Illustrative:** a diagram, authored fixture, or conceptual rendering.
- **Planned:** intended but not implemented.
- **Fictional framing:** diegetic language that makes no assertion about software capability.

Keep these states separate:

1. source implementation;
2. exact-revision build and test verification;
3. Pages artifact assembly and inspection;
4. explicit deployment authorization and deployment completion;
5. public-route observation;
6. independent runtime exercise.

A green build is not a deployment. A deployed static artifact is not proof that every described integration works. An animated SVG is not live telemetry unless it is connected to a real source-backed state.

## Ownership boundaries

| Concern | Owner |
|---|---|
| Shared narrative vocabulary, beat grammar, continuity, visitor handoffs | StoryBuilder |
| Gateway, host selection, browser routing, viewport/input adapters, WebPage scene/assets, WebPage Pages workflow | WebPage |
| Semantic GUI interaction and presentation contracts | GUI |
| Rendering/output representation | Renderer |
| Visualization and scene execution backends | Visualize |
| State-machine semantics | FSM_API |
| Composition and RuntimeAssembly | FSM_COS |
| Experience identity, content, and authored Experience behavior | Experiences and the relevant domain owner |
| Build, test, artifact, policy, and deployment evidence | Owning repository workflows / CiAi |
| Optional licensed media publication and delivery | CreatorNetwork, only under its verified contracts |

A link, common visual, or shared narrative does not establish a package dependency or runtime integration.

## Pages publication discipline

The WebPage Pages workflow builds and validates on development pushes and pull requests. Publication is a separate manual dispatch requiring `deploy=true` and a fresh exact-two-branch policy check. Keep this distinction visible in the site and workflow summaries.

- Work on `development`; leave `master` as the release-aligned state.
- Do not deploy, publish packages, or promote branches without explicit authorization.
- Do not delete branches.
- Preserve source/run provenance in the artifact.
- Verify the exact current head; historical successful runs are not evidence for a later SHA.

## Immediate implementation sequence

1. Reconcile the opening and Atlas against this contract without replacing the existing Gateway FSM with a decorative animation.
2. Browser-test the implemented Skip/Replay controls, reduced-motion and silent equivalence, keyboard/focus behavior, and return-to-Atlas path; keep any unsupported state explicit.
3. Add a machine-readable WebPage destination declaration with stable identity, exact source revision, purpose, ownership, ordered beats, evidence links, interaction mode, controls, accessibility, and handoffs.
4. Link every evidence card to the exact workflow/source/artifact it represents; display unavailable or stale evidence honestly.
5. Continue the Experience-owned content migration only through the canonical Experience/repository boundary and FSM_COS composition path. Do not invent a WebPage-side executable artifact resolver.
6. Run the exact-head .NET, browser, repository-source, and Pages artifact validations; inspect the resulting artifact before considering publication.
7. Coordinate changes to shared grammar with StoryBuilder issue [#26](https://github.com/TrentBest/StoryBuilder/issues/26), while keeping WebPage's technical content and proof repository-owned.

## Current verification checkpoint

The latest documented complete WebPage .NET/browser checkpoint is commit [`6f9e04ae6cad560181c66880eac1b868e0048603`](https://github.com/TrentBest/WebPage/commit/6f9e04ae6cad560181c66880eac1b868e0048603), workflow [47013071212](https://github.com/TrentBest/WebPage/actions/runs/47013071212). It covered the browser journey, repository-source integration, 844 SingularityHub tests, 5 LivingGui Experience tests, and 1 Pong Experience test.

The first-contact Skip/Replay implementation is on `development` in commits `77610ef` (PageFSM lifecycle operations), `e47afba` (host facade), `1787e83` (accessible controls), `6d37546` (Home event wiring), and `369a33a` (focused lifecycle tests). Documentation was reconciled in `0b6f8c7`. Exact-head .NET/browser and Pages artifact workflows must pass before this slice is called verified. The earlier successful run at `6f9e04ae6cad560181c66880eac1b868e0048603` remains historical evidence only. No Pages deployment or public-route check is claimed here.
