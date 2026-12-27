# Workshop Runtime Architecture

![Living GUI documentation lens: question, model, implementation, visible manifestation, and proof](https://raw.githubusercontent.com/TrentBest/WebPage/development/docs/assets/living-gui-documentation-lens.svg)

> **Evidence class:** architecture illustration, not live runtime telemetry. Follow the subject-specific source, view, fixture, or test below; if none exists, record that gap rather than implying it is implemented.


> This document describes the runtime boundary WebPage is proving.

## Ownership

~~~text
FSM_API
   └── deterministic state-machine semantics and primitives

FSM_Execution
   └── workflow execution, lifecycle, and outcomes

MicroBundleDomain
   └── MicroBundle contract and meaning

FSM_COS
   └── dependency closure / loading / arbitration / convergence / RuntimeAssembly

Experience
   └── describes the environment being requested

WebPage
   ├── loads the host manifest
   ├── selects startup and primary Experience entries
   ├── supplies the FSM_COS catalog
   ├── consumes RuntimeAssembly
   └── manifests the result in the browser
~~~

## Current startup contract

The host manifest is loaded before the running Experience is presented.

~~~text
webpage-host.manifest.json
        |
        +--> startup[]
        |      |
        |      +--> Workshop Moniker
        |
        +--> running[]
               |
               +--> Living GUI
                      |
                      +--> Moniker dependency
~~~

The manifest separates presentation startup from the primary running Experience.

The current primary root is MicroBundle 2102.

## FSM_COS composition

WebPage requests only the primary root:

~~~csharp
RuntimeAssembly = _compositionSystem.Execute(
    new RuntimeManifest(
        RuntimeId: 1,
        Bundles: PrimaryManifestExperience.MicroBundleIds
            .Select(BundleRequest.Unconfigured)
            .ToArray()));
~~~

The primary MicroBundle declares its own dependency:

~~~text
2102 LivingGuiExperienceMicroBundle
        |
        +--> 2110 MonikerMicroBundle
~~~

FSM_COS closes that graph.

WebPage does not manually recreate dependency traversal and does not request the Moniker as an unrelated second root.

## RuntimeAssembly versus execution

A RuntimeAssembly proves composition:

- requested roots were resolved;
- dependency closure succeeded;
- reachable capabilities were loaded;
- arbitration converged.

It does not mean the browser has finished executing the Experience.

After assembly:

~~~text
RuntimeAssembly
      ↓
primary Experience activation
      ↓
**current:** transitional WebPage PageFSM/LivingGuiFsm execution
      ↓
browser manifestation

**target:** canonical Experience/MicroBundle runtime → FSM_Execution workflow lifecycle/outcomes (using FSM_API primitives where appropriate) → browser manifestation
~~~

## Hub ownership

The WebPage Hub remains a host orchestration boundary.

It is not fabricated as another FSM_COS Experience merely to create a navigation destination.

The running Experience is the manifest's primary Experience.

The Hub may provide orchestration, arbitration, discovery, and presentation infrastructure around that Experience without changing the Experience identity.

## Package-first implementation rule

WebPage may contain proving-ground MicroBundles and host adapters.

When a capability is reusable:

~~~text
WebPage experiment
      ↓
identify canonical owner
      ↓
extract/package
      ↓
test package
      ↓
WebPage consumes package
      ↓
browser proves integration
~~~

FSM_API and FSM_COS are consumed as NuGet packages. Reusable Workshop functionality should follow the same direction.

## Verification loop

~~~text
change
  ↓
build
  ↓
tests
  ↓
observe
  ↓
documentation
  ↓
CI
  ↓
boundary complete
~~~

The proof must agree with the documentation.

## Deep Dive boundary

A Deep Dive is a WebPage educational capability.

It may inspect a composed Experience and explain it, but shared runtime packages must not depend upward on WebPage's Deep Dive provider.

> WebPage proves the architecture. It should not quietly become the architecture.

## Important current-state distinction

The RuntimeAssembly is currently a real composition artifact, but it is not yet the sole source of Living GUI execution state. The active WebPage still contains a transitional PageFSM/LivingGuiFsm implementation with extensive behavior tests. That implementation is migration debt and must be replaced only after the behavior contract in [`FUNCTIONALITY_PRESERVATION.md`](FUNCTIONALITY_PRESERVATION.md) is proven under the canonical package boundary. FSM_Execution is the canonical workflow-execution/lifecycle owner; this repository has not yet proven the adapter from its workflow contracts to WebPage's Hub process-group contracts. Keep `WorkflowDefinition`, `RuntimeAssembly`, and `WorkDescriptor` distinct until a concrete, tested adapter establishes their relationship.


## Spatial manifestation and browser interaction boundary

The current browser routes are not interchangeable scene hosts:

- `Pages/Explore.razor` is the 2D Workshop map/navigation Experience. Its empty-space click handler converts browser viewport coordinates through `wwwroot/Workshop/spatial-workshop.js` (`screenToWorld`) and requests avatar navigation. This is not a 3D ray query and does not produce a semantic GUI target identity.
- `Pages/Explore3D.razor` (also routed as `/rendering-lab`) owns a separate voxel-substrate canvas. Its visible controls are ordinary Blazor buttons and a range input.
- `wwwroot/Workshop/voxel-substrate-lab.js` currently creates its own WebGL context, voxel volume/surface mesh, camera matrix, and draw loop. It does not currently expose pointer-to-ray input, stable scene/entity/part identity, Renderer-selected frame provenance, or the shared Visualize browser runtime.

Therefore neither existing route currently proves a Visualize-backed world-space GUI surface. The voxel lab is a useful rendering experiment, but attaching GUI callbacks to its existing controls would not prove a spatial hit against a presented scene.

### Intended host-to-manifestation path

The existing Visualize browser live-frame contract in [BROWSER_LIVE_FRAME_HOST_V1](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/BROWSER_LIVE_FRAME_HOST_V1.md) provides the manifestation endpoint. The producer/host path is:

1. The Experience/domain adapter supplies an authoritative immutable scene snapshot with stable entity/part IDs and source revision.
2. The WebPage host acquires and versions observer/camera state.
3. Renderer evaluates that exact source/observer pair and selects the frame.
4. The host exports the selected frame through the existing Visualize C# exporter and submits the immutable v1 envelope through the shared browser runtime.
5. The host resolves real pointer/ray observations against the exact presented frame and maps a verified scene hit to the active GUI semantic surface/target snapshot.
6. GUI validates semantic target membership and content revision; WebPage applies host policy/authorization and dispatches to the authoritative domain owner.
7. The host refreshes the GUI from the domain's acknowledged state.

Renderer owns observer-relative representation and frame selection; Visualize owns manifestation/backend execution; GUI owns semantic presentation contracts; WebPage owns browser input, host lifecycle, policy and dispatch; the domain owner owns authoritative behavior/state. None of these steps should be simulated by a second scene graph or an invented parallel renderer in WebPage.

### Current maturity and blocking seam

The shared Visualize runtime validates and submits immutable frames, but it does not acquire a camera, select Renderer frames, perform locomotion/collision, resolve spatial GUI hits, or authorize domain commands. The current WebPage voxel lab does not yet supply the authoritative scene snapshot/observer producer required by that runtime.

The next implementation slice is consequently not a standalone browser input adapter. It is a first real Visualize-backed scene snapshot with stable identities and source revision, paired with a host-owned observer refresh path. Once that exists, the host can implement and test exact-frame pointer/ray resolution and the GUI semantic-target handoff against something that is actually presented.

FSM_UserIO remains a separate dependency decision. Do not add its package/project reference until CiAi's exact candidate dependency-edge gate and explicit authorization evidence pass. General repository CI success is not that approval.

**Evidence boundary:** source inspection of the current Explore routes and voxel lab establishes the current limitations above. The Visualize contract establishes the available frame-submission path. Neither is evidence of a live browser-hosted world-space workstation; that remains unimplemented and unverified.
