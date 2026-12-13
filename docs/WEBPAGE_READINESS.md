# WebPage Readiness Checklist

![Living GUI documentation lens: question, model, implementation, visible manifestation, and proof](https://raw.githubusercontent.com/TrentBest/WebPage/development/docs/assets/living-gui-documentation-lens.svg)

> **Living GUI lens.** Trace each claim to source, visible manifestation, and executable evidence. The shared animated loop is an orientation illustration—not runtime telemetry. Label implemented, illustrated, proposed, and unverified claims honestly.

This is the active release ledger for the browser host. A green build is necessary, not sufficient: the browser must demonstrate the promised behavior and architecture boundaries.

## Latest cumulative checkpoint — 2026-12-12 (authoritative)

The following evidence supersedes the earlier checkpoint entries below for the current `development` candidate:

- **Candidate:** [`214bc329b7bcdb439cae35a6615dd47c9e7ed803`](https://github.com/TrentBest/WebPage/commit/214bc329b7bcdb439cae35a6615dd47c9e7ed803). This cumulative candidate includes the catalog-source corrections in [`c6b2e17`](https://github.com/TrentBest/WebPage/commit/c6b2e175b163f543695037fc6d6f8c4f7d06f675), the NuGet publisher-profile snapshot and historical-version caveat in [`b7ae22f`](https://github.com/TrentBest/WebPage/commit/b7ae22f190f4392beb77ed70fde5312790105d57), and the Experiences/WebPage ownership boundary refinement in [`b6758d1`](https://github.com/TrentBest/WebPage/commit/b6758d1b110062fd6b079411c5c25a6b2c1b17a5) and [`214bc32`](https://github.com/TrentBest/WebPage/commit/214bc329b7bcdb439cae35a6615dd47c9e7ed803).
- **.NET, browser, and source integration:** [run 49037750384](https://github.com/TrentBest/WebPage/actions/runs/49037750384) passed both jobs. The browser-host job passed restore/build, Playwright host journey, SingularityHub tests, LivingGui Experience tests, and Pong Experience tests. The source-integration job passed the 15-repository checkout/build lane, Singularity City owner-contract checks, Physics coordinate-adapter tests, Singularity Studios stage-plan regeneration/verification, live Renderer source smoke, and City rendering proof upload.
- **Pages artifact:** [run 49037750616](https://github.com/TrentBest/WebPage/actions/runs/49037750616) passed Experience staging and tests, Blazor WebAssembly publish, source-provenance assembly, artifact upload, and CiAi validation of the immutable source pin, canonical repository manifest, weighted progress declaration, and exact-commit AgentOnboarding admission contract. The uploaded `github-pages` artifact is 16,482,446 bytes with SHA-256 digest `a03e920aac496191514e620f419484669ef98cc325e76e52f23cfea507386668`. The `deploy` job was **skipped**; this is a validated artifact, not a deployment or live-route verification.
- **Sith Policy:** [run 49037750393](https://github.com/TrentBest/WebPage/actions/runs/49037750393) passed.
- **Branch policy:** the current branch search returned exactly `development` and `master`; `master` remains untouched.
- **Ownership truth:** WebPage stages the Experiences Observatory artifact and owns browser hosting/navigation/presentation. Experiences owns Experience behavior and its lifecycle contract. The intended chain is MicroBundleRepository artifact → FSM_COS composition → FSM_API execution → host presentation, but the Living GUI execution/lifecycle extraction remains open under [Experiences #8](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/8). The passing CI validates current compatibility behavior; it does not close that architectural gap.
- **Coordination:** StoryBuilder remains the owner of narrative canon/continuity; WebPage remains the owner of browser hosting, visitor navigation, and artifact provenance. Holiday Sudoku remains the first featured playable Experience at `/experiences/observatory/sudoku/`.
- **Authorization:** no deployment, merge, release, package publication, or branch deletion was performed.

## Current baseline

- **Integration branch:** `development`; the repository currently has exactly the permitted `development` and `master` branches. `master` remains untouched.
- **Latest implementation change before this ledger refresh (2026-12-12):** [`6c84d8a`](https://github.com/TrentBest/WebPage/commit/6c84d8a1e413d546f5cc65c53f28fca55bafe34e). It follows catalog ownership correction [`c0595d6`](https://github.com/TrentBest/WebPage/commit/c0595d67e6af173d09ffbff14f45c4ae6992c891) and updates all three direct ASP.NET Core host package references from 10.0.15 to patched 10.0.16 after CI surfaced [GHSA-rqwp-67g9-2w53](https://github.com/advisories/GHSA-rqwp-67g9-2w53). The fix is validated by the successful .NET/browser/source-integration run 49011419648 and Pages artifact run 49011420056; neither run deployed the site.
- **Latest verified full validation checkpoint:** security-fix candidate [`6c84d8a`](https://github.com/TrentBest/WebPage/commit/6c84d8a1e413d546f5cc65c53f28fca55bafe34e), validated by both .NET workflow jobs in [run 49011419648](https://github.com/TrentBest/WebPage/actions/runs/49011419648), Pages artifact validation in [run 49011420056](https://github.com/TrentBest/WebPage/actions/runs/49011420056), and Sith Policy in [run 49011419657](https://github.com/TrentBest/WebPage/actions/runs/49011419657).
- **Verified .NET/browser and source-integration jobs:** [run 49011419648](https://github.com/TrentBest/WebPage/actions/runs/49011419648) passed both jobs. The browser-host job passed restore/build, Playwright browser-journey smoke, host build, SingularityHub tests, LivingGui Experience tests, and Pong Experience tests. The source-integration job passed owner-contract checks, WebPage source-mode restore/build, Physics coordinate-adapter tests, Singularity Studios stage-plan regeneration/verification, and live Renderer source smoke; it also uploaded the City rendering proof screenshot. The previous checkpoint [run 48478796986](https://github.com/TrentBest/WebPage/actions/runs/48478796986) remains historical evidence.
- **Verified Pages artifact:** [run 48478797301](https://github.com/TrentBest/WebPage/actions/runs/48478797301) passed host build, Experiences Observatory staging, artifact assembly, source-provenance embedding, upload, and CiAi repository/progress/AgentOnboarding contracts. The deployment job was **skipped**; this is a validated artifact, not a publication or live-route verification.
- **CiAi and policy:** [Sith Policy run 48478796919](https://github.com/TrentBest/WebPage/actions/runs/48478796919) passed on `54ad306`. The branch inventory remains exactly `development` and `master`; `master` is untouched.
- **Security-fix candidate `6c84d8a`:** [Pages run 49011420056](https://github.com/TrentBest/WebPage/actions/runs/49011420056) passed Observatory staging, bundled-Experience tests, Blazor WebAssembly publish, provenance assembly, artifact upload, and CiAi contract validation; deployment was skipped. [Sith Policy run 49011419657](https://github.com/TrentBest/WebPage/actions/runs/49011419657) passed. Both jobs in .NET Tests run [49011419648](https://github.com/TrentBest/WebPage/actions/runs/49011419648) completed successfully: browser host/Playwright and Experience tests passed, as did the 15-repository source-integration lane, Physics adapter tests, Singularity Studios stage-plan checks, and Renderer source smoke. The preceding pre-fix run [49011287187](https://github.com/TrentBest/WebPage/actions/runs/49011287187) failed restore on vulnerable `Microsoft.Extensions.Validation` 10.0.15 (NU1903); that source predates the 10.0.16 update.
- **History caution:** the current GitHub comparison reports `development` substantially ahead of and behind `master`. This is not an instruction to merge or synchronize either branch; preserve the two-branch policy and inspect ancestry before any future promotion.
- **Holiday Sudoku:** the Experiences-owned Observatory is staged into the WebPage artifact at `/experiences/observatory/`, with Sudoku at `/experiences/observatory/sudoku/`. The exact Experiences source revision is embedded in build provenance; WebPage does not own Sudoku rules.
- **StoryBuilder boundary:** StoryBuilder owns narrative canon and continuity; WebPage owns browser hosting, navigation, and artifact provenance. The shared diegetic Pages journey remains coordinated through [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21) and [StoryBuilder #17](https://github.com/TrentBest/StoryBuilder/issues/17).
- **Azure Static Web Apps:** the Azure workflow was skipped on checkpoint `ffe2969`. No Azure or GitHub Pages deployment is claimed.
- **Catalog ownership correction (2026-12-12):** the Repositories page now links Experiences to its authoritative repository and describes WebPage's role as artifact staging/browser hosting. This is a source-level correction only; the later commit still needs its own CI evidence.
- **No package publication, release creation, merge, branch deletion, or deployment has been performed.**

## Release readiness

**Estimated release readiness: 72%.** This is an engineering estimate, not a test pass rate. The on-demand `RuntimeObservationPanel` displays an immutable snapshot through the active execution adapter alongside manifest identity/version, selected startup and primary Experiences, composition result, execution-owner disclosure, lifecycle-binding status, and direct source/test links. The host presentation now reads through `FSM.ExecutionRuntime`; the adapter rejects assemblies missing required Experience bundles, and regression tests verify adapter tick/observation routing. The full Playwright journey and both CI jobs passed on runtime candidate [`9d65f67`](https://github.com/TrentBest/WebPage/commit/9d65f67c9c59355becc907869642778cbcc1b219) in [run 4100 / 39278781274](https://github.com/TrentBest/WebPage/actions/runs/39278781274). The latest ownership-documentation correction, [`127510f`](https://github.com/TrentBest/WebPage/commit/127510f62fd0a037a475309d5500bd93794400ab), passed both .NET workflow jobs in [run 4107 / 39315667283](https://github.com/TrentBest/WebPage/actions/runs/39315667283). The latest ledger revision [`1b6f16a`](https://github.com/TrentBest/WebPage/commit/1b6f16a8fa8b40fda5ea05e7570f857210c4ebfd) passed both jobs in [run 4110 / 39317422692](https://github.com/TrentBest/WebPage/actions/runs/39317422692). These results validate the recorded source/evidence corrections, but do not transfer lifecycle execution ownership to an Experience-owned runtime.

The current [Experiences development tree](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/development) has real host-independent foundations: `src/Contracts/ExperienceManifest.cs` and `ExperienceManifestResolver.cs` define stable Experience identity, immutable artifact roots, semantic requirements/provider resolution, and artifact dependency closure; `src/LogicPuzzles.FsmApi/` contains the Sudoku FSM_API adapter. The resolver explicitly does not perform IO, load executable code, select a host, or own lifecycle. These contracts do not close the Living GUI execution gap: no Living GUI runtime implementation or Experience-owned lifecycle/observation contract was found in the current source tree. The canonical extraction remains tracked at [Experiences #8 — Extract Living GUI into canonical Experience MicroBundle](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/8).

Why it is **not** higher yet:
- The manifest-selected `RuntimeAssembly` proves composition and dependency closure, but does **not** own or activate the primary Experience lifecycle.
- The current 33 ms WebPage heartbeat still advances the compatibility `PageFSM → LivingGuiFsm → PageStateContext` path.
- No end-to-end test yet proves that the manifest-selected primary Experience owns the visitor-visible lifecycle and that the browser renders observations from that owner.
- Actual desktop/tablet/mobile visitor review and final release safeguards remain outstanding.

**Confidence:** high for the cited CI outcome and source facts; medium-low for the percentage because the execution bridge remains a substantial engineering gate. The number must rise through implementation and verification, not by relabeling open gates.

Progress scale: 0% = no release evidence; 100% = technical release gates verified, final-code CI green, and visitor experience reviewed. Readiness does not itself authorize publication or deployment; explicit human approval remains a separate required release action.

## Readiness gates

### Host contract and composition

- [x] Host manifest is loaded and parsed by `WorkshopExperienceService`.
- [x] Manifest selects startup and primary-running Experience entries.
- [x] Primary root 2102 declares the canonical Moniker dependency 2110.
- [x] FSM_COS composition proof asserts dependency closure for 2102 → 2110.
- [x] Composition catalog creates isolated bundle instances for separate compositions.
- [ ] Add an end-to-end test proving startup-to-primary transition is driven by the manifest-selected `RuntimeAssembly`, not only the transitional page runtime.

Evidence: `SingularityHub.Tests/WebPageHostManifestTests.cs`, `TheSingularityWorkshop/Services/WorkshopExperienceService.cs`, and `TheSingularityWorkshop/Workshop/Composition/WorkshopCompositionCatalog.cs`.

### Execution ownership and behavior preservation — principal release blocker

- [x] Migration debt is documented honestly; transitional execution is not falsely described as migrated.
- [x] Preservation contract covers the 100-slot population, independent organism FSMs, deterministic targets, travel, planting, growth, reproduction, reduction/recovery, gravity, and browser coordinate space.
- [x] Define a host-side `IExperienceExecutionRuntime` seam and manifest-bound compatibility adapter; validate that every declared Experience MicroBundle exists in the composed assembly before activation.
- [x] Route host ticks, state reads, and immutable observations through the active adapter; preserve the same `PageFSM` during the compatibility phase.
- [ ] Replace the compatibility adapter's delegated `PageFSM` lifecycle with an Experience-owned execution contract, then render from that authoritative owner without a parallel execution path.
- [ ] Keep existing behavior tests green during migration; remove old paths only after replacement and parity proof.
- [ ] Resolve the neutral resource/compute declaration contract with the owning MicroBundleDomain/FSM_COS packages before implementing it in WebPage.

Evidence: [functionality preservation ledger](FUNCTIONALITY_PRESERVATION.md), [current vertical slice](CURRENT_VERTICAL_SLICE.md), `WorkshopExperienceService.cs`, `FSMManagerService.cs`, `PageFSM.cs`, and `LivingGuiExperienceMicroBundle.cs`. Canonical destination and acceptance sequence: [Experiences issue #8](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/8); investigation confirms no reusable Living GUI runtime contract exists in the current Experiences tree.

The current `LivingGuiExperienceMicroBundle` is a composition capability: `Load` validates context and `Arbitrate` returns false; it does not expose simulation state, lifecycle transitions, or a tick/observation API. `WorkshopExperienceService.SwitchManifestAsync` composes and activates `RuntimeAssembly`, records the manifest-selected startup/primary entries, and sets its presentation state to `Moniker`; that is composition activation, not primary lifecycle execution. `FSMManagerService` still owns a 33 ms `PeriodicTimer` and calls `ExecutionRuntime.Tick()`; the current `PageFsmExecutionRuntime` delegates that tick to `Page.Update()`. Therefore composition and adapter binding are real, but lifecycle ownership has not yet moved to the selected Experience. FSM_COS assigns Experience startup, scheduling, and host lifecycle to the host; do not add these responsibilities to the composition kernel or pretend a docs-only change closes the gap.

### Visitor experience and living documentation

- [ ] Inspect the actual browser journey at desktop, tablet, and narrow/mobile widths: gateway → Moniker → primary Experience.
- [ ] Confirm the experience fits the client area without unintended page scrolling or clipped controls.
- [x] Shared lens embedded across all 88 indexed Markdown documents under `docs/`.
- [ ] Complete subject-specific visual/evidence audit: each document must link its actual view, source, fixture, browser journey, or test—not merely repeat the shared illustration.
- [x] Add an on-demand runtime-observation component backed by one immutable snapshot, with lifecycle flags, tick counters, population, and an explicit execution-ownership caveat.
- [x] Verify panel open, refresh, and close interactions in the Playwright browser journey.
- [x] Expose manifest/version, selected startup/primary Experiences, composition result, current execution owner, manifest-lifecycle binding status, and source/test links; verify those fields in Playwright.
- [ ] Replace the compatibility execution path with a manifest-selected runtime contract and prove behavior parity.
- [ ] Reconcile public README, current vertical slice, and visible behavior after architecture changes.
- [ ] Add validation so new or edited documents cannot silently omit their living-view entry point and evidence classification.

Tracking: [living GUI coverage ledger](LIVING_GUI_COVERAGE.md), [architecture audit](ARCHITECTURE_AUDIT.md), and [theory](THEORY.md). The coverage ledger intentionally distinguishes shared-lens coverage from subject-specific completion.

### CI and release safeguards

- [x] Runtime candidate `9d65f67` passed both .NET CI jobs, including the browser journey, execution-adapter binding/tick tests, Living GUI tests, Experience tests, Renderer source smoke, and city-rendering proof screenshot: [run 4100 / 39278781274](https://github.com/TrentBest/WebPage/actions/runs/39278781274).
- [x] Source candidate `127510f` passed both .NET workflow jobs: [run 4107 / 39315667283](https://github.com/TrentBest/WebPage/actions/runs/39315667283). It corrects bundle documentation so it does not imply that the composition bundle owns lifecycle scheduling; this is a source-description correction, not a runtime migration. The latest readiness-ledger revision `6c7fe1f` also passed both .NET workflow jobs: [run 4111 / 39319233366](https://github.com/TrentBest/WebPage/actions/runs/39319233366). Earlier documentation candidates also passed: `e2b40c7` in [run 4105 / 39311139425](https://github.com/TrentBest/WebPage/actions/runs/39311139425), `a171c2d` in [run 4104 / 39309999095](https://github.com/TrentBest/WebPage/actions/runs/39309999095), and `b89cc8a` in [run 4103 / 39286432177](https://github.com/TrentBest/WebPage/actions/runs/39286432177).
- [x] Earlier successful code-candidate run 39195465334 remains historical evidence for `8ec877b`; it is not used as the current baseline.
- [x] Previously inspected Azure workflow outcome was skipped, not deployed; no deployment is claimed.
- [x] Verify the immutable runtime-observation API on commit `4f56ba5`: [CI run 39185455518](https://github.com/TrentBest/WebPage/actions/runs/39185455518) passed both jobs.
- [x] Verify the initial visitor-visible runtime-observation component on commit `4f3fd79`: [CI run 39192108299](https://github.com/TrentBest/WebPage/actions/runs/39192108299) passed both jobs.
- [x] Verify manifest/composition/execution diagnostics and their browser assertions on commit `6fa578e`: [CI run 39192970280](https://github.com/TrentBest/WebPage/actions/runs/39192970280) passed both jobs.
- [x] Reconcile branch hygiene with the repository's master/development-only policy; the current branch inventory contains exactly `development` and `master`.
- [ ] Confirm release versioning, package/workflow gates, and public-facing documentation on the final candidate.
- [ ] Explicit human approval before publishing packages, creating a release, or deploying.

## Immediate engineering sequence

1. [x] **Define the host seam.** `IExperienceExecutionRuntime` now exposes lifecycle actions, ticking, owner identity, and immutable observation; the current implementation remains a clearly named compatibility adapter.
2. [x] **Bind the selected Experience.** The manifest-selected assembly is validated for required MicroBundle IDs and the adapter is activated with the manifest; failed candidate composition/binding must leave the prior active runtime intact.
3. [x] **Expose evidence in the living GUI.** The on-demand observation panel reports manifest identity, composition, selected Experience, adapter ownership/binding, lifecycle state, population/phase, and source/test links. Automated browser smoke verifies opening, refresh, and closing; its mobile-fit assertion is not a substitute for the outstanding desktop/tablet/mobile visual review.
4. **Transfer lifecycle ownership and prove parity.** Implement the runtime in the canonical Experiences repository under [issue #8](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/8), then replace the compatibility adapter's delegated `PageFSM` tick and regression-test startup → Moniker → Living GUI → population/reproduction/gravity/navigation before removing the transitional path.
5. **Finish visitor and release review.** Complete desktop/tablet/mobile visual review, subject-specific living-documentation evidence audits, branch hygiene, and release-workflow safeguards. Run final CI on the final code candidate.

Do not remove the transitional runtime before its replacement passes parity tests. Do not claim the shared SVG is live telemetry. Do not publish or deploy without explicit authorization.
