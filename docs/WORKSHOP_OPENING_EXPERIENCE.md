# Workshop Opening Experience

![Living GUI documentation lens: question, model, implementation, visible manifestation, and proof](https://raw.githubusercontent.com/TrentBest/WebPage/development/docs/assets/living-gui-documentation-lens.svg)

> **Evidence class:** architecture illustration, not live runtime telemetry. Follow the subject-specific source, view, fixture, or test below; if none exists, record that gap rather than implying it is implemented.


The public landing page is the Workshop's perception boundary.

It is also the first practical lesson in how the architecture works.

## Current opening contract

The host manifest is loaded first.

~~~text
WEBPAGE BOOT
   ↓
manifest + FSM_COS composition
   ↓
opening statement: “If an image is worth a thousand words…”
   ↓
opening question: “How many words is a living image worth?”
   ↓
visitor entry gateway
   ↓
Living GUI population
   ↓
Moniker reveal
   ↓
gravity + three-second presentation
   ↓
manifest-driven Workshop Hub
   ↓
living Moniker owns the primary panel by default
   ↓
visitor selects THE WORKSHOP, ANYAPP, or SUPPORT
   ↓
only the selected destination replaces the Moniker
~~~

The manifest declares one startup Moniker, the primary Living GUI Experience, and the visitor-facing hub destinations AnyApp and Support.

When the hub arrives, the Moniker remains the selected primary-panel experience. No destination is activated automatically. The upper-left tabs are explicit visitor choices; selecting AnyApp or Support replaces the Moniker panel until the visitor chooses another tab.

The model permits multiple startup Experiences. They are presentation surfaces. The primary running Experience remains a separate manifest concern.

## Current implementation and shared cinematic alignment

The sequence above is implemented as two distinct visitor decisions, not one automatic animation:

1. **Arrival gate:** `Home.razor` initially renders the Workshop monolith and its explicit entry button. This is a presentation gate; it does not itself advance PageFSM.
2. **First contact:** after that button is selected, PageFSM presents the statement/question transition and then the gateway.
3. **Authoritative entry:** the gateway's `ENTER THE WORKSHOP` action calls `FSM.RequestEnter()`. The best-effort browser visit marker is written afterward and cannot block entry.
4. **Living reveal:** PageFSM advances through gateway exit, Living GUI ignition/population, Moniker reveal, gravity, navigation arrival, and the running Hub.
5. **Visitor agency:** the Moniker remains the selected primary panel until the visitor selects a manifest destination.

The entry and Moniker presentation have responsive styling and `prefers-reduced-motion` overrides across first-contact transitions and the later hub-arrival animations. The opening does not require audio. Visitor-controlled **Skip and Replay** are implemented as explicit PageFSM operations and exposed as native, keyboard-operable buttons. The exact-head .NET and Pages artifact workflows are the verification gate for this implementation.

### Implemented Skip/Replay behavior

The controls preserve the two visitor decisions above:

- **Skip** is available only during the statement/question first-contact states and only while no entry request has been latched. It transitions the authoritative PageFSM to Gateway; it does not call `RequestEnter`, start Living GUI population, or bypass the visitor's gateway choice. If entry intent was requested early, the Skip control is hidden and the operation is rejected.
- **Replay** is available only at Gateway while entry has not been requested. It returns PageFSM to the first statement state without replacing or resetting PageFSM, PageStateContext, Hub, the active execution adapter, manifest selection, or RuntimeAssembly.
- Both operations are state-gated and idempotent. Repeated/stale requests return false without changing state; after gateway entry is requested, neither operation is available.
- Controls are native buttons with accessible names and visible focus styling. The opening remains silent and retains its reduced-motion path.

The transitions live in PageFSM and are exposed through FSMManagerService. Home.razor only routes the visitor's action and requests a render; it does not simulate lifecycle progression with a visibility flag or presentation timer. Focused lifecycle tests in `SingularityHub.Tests/FirstContactNavigationTests.cs` cover Skip from all three first-contact states, concurrent Skip requests, replay identity preservation, idempotence, and rejection after entry intent. Browser verification runs in the exact-head `.NET Tests` browser-journey job. It exercises the Skip → Gateway → Replay → normal-entry journey and a separate fresh-page Skip → Gateway → Enter → RUNNING journey, inspects the authoritative runtime observation flags, then selects the manifest-backed Welcome destination and verifies its Workshop floorplan; the Pages workflow independently builds and validates the deployable artifact.

Source of truth: `TheSingularityWorkshop/Pages/Home.razor`, `TheSingularityWorkshop/Components/FirstContactView.razor`, and `TheSingularityWorkshop/Services/PageFSM.cs`. The manifest declares the startup and primary roots; PageFSM still owns the transitional browser presentation lifecycle. Repository instructions classify PageFSM, PageStateContext, and FSMManagerService as migration debt; do not extend them into a permanent WebPage-owned runtime or add another heartbeat while FSM_Execution ownership is being reconciled (#123/#124).

## Why this matters

The Moniker is visible first, but WebPage does not manually compose the Moniker as an unrelated root.

The primary root is LivingGuiExperienceMicroBundle 2102.

That MicroBundle declares MonikerMicroBundle 2110 as a dependency.

Therefore:

~~~text
manifest
   ↓
2102
   ↓
FSM_COS dependency closure
   ↓
2110
   ↓
RuntimeAssembly
   ↓
Moniker presentation
   ↓
Living GUI execution
~~~

This is an architectural demonstration, not just a startup animation.

## FSM_API presentation rule

Meaningful lifecycle behavior belongs to FSM_API.

GUI builders describe semantic presentation.

CSS and browser APIs manifest that presentation.

~~~text
FSM_API
   ↓
state / timing / lifecycle

GUI builder
   ↓
semantic structure

browser / CSS
   ↓
visual manifestation
~~~

A timer in a Razor component is not an acceptable replacement for a runtime lifecycle state machine merely because the timer is convenient.

## Visitor-facing principle

> Show the behavior before asking the visitor to understand the machinery.

The page should demonstrate real Workshop technology first. The repository and Deep Dive surfaces then explain why the demonstration works.

## Evidence boundary

Every public claim should correspond to executable code, a test, a manifest, a RuntimeAssembly inspection, a benchmark, or an explicitly labeled future direction.

If a presentation beat is not implemented, call it a direction or experiment.

## Human agency

The opening should invite curiosity without silently making consequential decisions for the visitor.

The visitor decides what to enter, create, change, publish, or commit.

*The browser is the manifestation. The architecture is underneath it.*
