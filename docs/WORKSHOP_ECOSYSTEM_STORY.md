# The Singularity Workshop — One Story, Many Tools

> **The Workshop is a composable engineering ecosystem for building behavior-rich software and the experiences built on top of it.** Its purpose is not to replace every framework or application. It is to make complex behavior explicit, capabilities reusable, composition inspectable, and the resulting systems usable across different hosts and domains.

This is the shared narrative for the public WebPage, repository READMEs, package pages, demonstrations, and contributor onboarding. It is a messaging contract, not a substitute for each repository's technical authority.

## The visitor promise

A visitor should be able to answer five questions without already knowing the Workshop:

1. **What can I make?** Stateful applications, interactive tools, simulations, agents, games, digital worlds, and domain-specific workflows.
2. **What problem does the Workshop solve?** It separates behavior, capability contracts, composition, execution, presentation, and domain ownership so a large system does not collapse into one monolithic application.
3. **Why should I care?** Reuse focused capabilities, make behavior inspectable and testable, choose the host that fits, and grow a system without forcing every concern into one framework.
4. **Can I see it?** Follow a demonstration from visible behavior to the owning package, implementation, tests, and measurements.
5. **How do I begin?** Start with one concrete problem and adopt only the layers that solve it.

## The common pitch

The Workshop is built around a simple progression:

- **Define what a capability is.** MicroBundleDomain provides neutral identity and contract concepts.
- **Describe how behavior changes.** FSM_API provides explicit state-machine execution primitives.
- **Assemble what an Experience needs.** FSM_COS resolves declared capability dependencies and produces a RuntimeAssembly.
- **Run the right work.** FSM_Execution and domain-owned systems provide execution models and workflows where applicable.
- **Present the result where people use it.** GUI and host applications provide the appropriate manifestation without owning the underlying domain behavior.
- **Prove what happened.** Tests, benchmarks, source, versioned contracts, and observable demonstrations support claims.

This is a conceptual map, not a claim that every repository is already connected in every runtime path. The current implementation and proof for each integration must be stated on its own page.

## Why the boundaries matter

| Boundary | Question it answers | Why it exists |
|---|---|---|
| FSM_API | How does behavior transition and execute? | Keep behavior explicit, portable, and independently testable |
| MicroBundleDomain | What is this reusable capability and what does it declare? | Give independently authored capabilities a neutral contract |
| FSM_COS | What capabilities belong in this requested runtime? | Centralize dependency closure, loading, arbitration, and assembly |
| FSM_Execution | How is work executed across execution models? | Separate execution orchestration from domain meaning |
| GUI / Renderer / Visualize | How is information manifested and inspected? | Separate semantic state and geometry from a particular presentation |
| WebPage / AnyApp / MyVR | Where does the Experience run? | Let browser, desktop, and immersive hosts serve their environments |
| Domain repositories | What does this world, laboratory, bot, or simulation mean? | Keep authoritative domain rules with the system that owns them |

A boundary is valuable only when its contract is real and its integration is proven. Do not sell a proposed connection as a completed feature.

## Find your starting point by the problem you have

### I need behavior that is explicit and testable

Start with [FSM_API](https://github.com/TrentBest/FSM_API). It is the state-machine foundation for defining and executing stateful behavior without tying the model to a particular UI or game engine. Then study [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) when you need to assemble a larger runtime from declared capabilities.

### I need reusable capabilities rather than another monolith

Start with [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain) for the contract, then [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) for composition. The intent is to select a focused set of capabilities for an Experience rather than install every feature into every host.

### I need user interaction and interfaces

Explore [FSM_UserIO](https://github.com/TrentBest/FSM_UserIO) for reusable input/ability concepts and [GUI](https://github.com/TrentBest/TheSingularityWorkshop.GUI) for semantic presentation building blocks and host adapters. [WebPage](https://github.com/TrentBest/WebPage) demonstrates the browser host; [AnyApp](https://github.com/TrentBest/AnyApp) explores a desktop host. These are different manifestations, not competing domain runtimes.

### I need simulations, experiments, or physical behavior

Start with [Physics](https://github.com/TrentBest/TheSingularityWorkshop.Physics) for physical models and numerical methods, and [Singularity Laboratories](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories) for experiment, campaign, execution, and result workflows. [Renderer](https://github.com/TrentBest/TheSingularityWorkshop.Renderer) and [Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize) address the path from data/geometry to visible output. Their integration maturity must be read from their own evidence.

### I need movement, gestures, or embodied interaction

Explore [Gestures](https://github.com/TrentBest/TheSingularityWorkshop.Gestures), [Physics](https://github.com/TrentBest/TheSingularityWorkshop.Physics), and [FSM_UserIO](https://github.com/TrentBest/FSM_UserIO). The goal is to treat interaction as a composable system with explicit inputs and behavior, rather than hard-code every interaction into a particular experience.

### I need AI-facing protocols, grammar, or command boundaries

Explore [ProtocolAi](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi), [GrammarAi](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi), [CommandAi](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi), and [HeadlessAi](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi). These address distinct layers—protocol vocabulary, structured language, validated command intent, and provider/host integration. Do not collapse them into a single vague “AI framework” claim.

### I want to build a world or an application on top

Look at [Singularity City](https://github.com/TrentBest/TheSingularityWorkshop.SingularityCity) for the city domain, [raWWar](https://github.com/TrentBest/raWWar) for a world/application testbed, and [SingularityBot](https://github.com/TrentBest/TheSingularityWorkshop.SingularityBot) for a concrete agent application. These projects are where reusable technology is challenged by actual domain requirements. Their feature maturity is project-specific.

## Why performance and diversity belong together

The Workshop's ambition is not “one abstraction for everything.” It is a set of focused systems that can be combined when useful and omitted when unnecessary.

That creates several engineering obligations:

- Keep hot paths small and measure overhead against straightforward alternatives.
- Prefer compact, stable identities and efficient runtime representations where the domain supports them.
- Avoid loading capabilities an Experience does not request.
- Separate domain data from rendering and host-specific presentation.
- Support different execution and hosting models without pretending they have identical constraints.
- Publish benchmarks with workload, environment, baseline, and methodology. Never turn an isolated benchmark into a universal performance guarantee.
- The [FSM_API Benchmark Lab](https://github.com/TrentBest/FSM_API_Benchmark) provides a concrete matched-workload example: application logic alone versus integer-backed and string-backed FSM execution, with an [executive performance brief](https://trentbest.github.io/FSM_API_Benchmark/). Its own documentation explains the workload and limits; do not generalize its results beyond that evidence.

Performance claims must link to reproducible measurements. Diversity claims must link to actual supported integrations, not merely a diagram of possible hosts.

## The proof ladder

Every public demonstration should make it easy to move through this ladder:

1. **Witness** — see the behavior or output.
2. **Understand** — learn the problem and the boundary being demonstrated.
3. **Inspect** — open the owning repository, source, and versioned contract.
4. **Verify** — inspect tests, CI, benchmark methodology, or runtime evidence.
5. **Reuse** — follow a minimal getting-started path and know which package/host is needed.

A screenshot proves appearance at one moment. A fixture proves a contract example. A passing test proves the assertion it executes. A benchmark proves only the measured workload under its stated conditions. A live end-to-end demonstration proves the exact journey it actually exercises.

## Shared repository message template

Every repository's public introduction should answer, in this order:

1. **Purpose:** one sentence describing the problem this repository owns.
2. **Why it exists:** the limitation or coupling it removes.
3. **What it provides:** concrete public capabilities, not aspirational labels.
4. **How it fits:** upstream dependencies and downstream consumers.
5. **See it:** a working example, demo, diagram, or honest statement that no live demo exists yet.
6. **Prove it:** build/test/benchmark/CI evidence with dates or exact revisions.
7. **Use it:** install/setup instructions and a minimal first task.
8. **Status:** current, in progress, proposed, and unsupported items clearly separated.

Use consistent language across repositories, but do not force identical marketing copy onto different technical domains. Each owner explains its own truth.

## WebPage's role in the story

WebPage is the public front door and browser proving ground. It should help a visitor choose a path, witness a demonstration, understand the technology behind it, and follow the path to the authoritative source.

The first featured playable Experience is **Holiday Sudoku**. Its puzzle domain and authored browser manifestation belong to Experiences; WebPage stages the Experiences Observatory as part of its own Pages artifact, launches the puzzle from the Workshop demo deck, and records the exact external source revision in artifact provenance. The browser puzzle is currently a playable presentation prototype; the separate C# domain and FSM_API adapter are not represented as an end-to-end browser bridge.

It is not the owner of every domain shown here. Singularity City owns City semantics; Singularity Laboratories owns laboratory semantics; Physics owns physical models; the runtime and GUI repositories own their respective reusable contracts. WebPage owns the browser host, visitor navigation, browser adapters, and the public learning journey.

The public path should feel like one connected Workshop:

**Idea → capability → behavior → composition → execution → manifestation → proof → something the visitor can build.**

## WebPage publication evidence

The WebPage **Pages Publication Observatory** is the host's publication-evidence instrument. It lets visitors inspect the exact Pages source revision, workflow run, staged payload digest, and Experiences source revision, then follow the separate CiAi, owner-authorization, deployment, and live-observation gates. It does not make a successful artifact build synonymous with publication, and it does not duplicate StoryBuilder's narrative canon or CiAi's policy authority.

## Current limitations

This story describes the ecosystem's intended coherence, not a claim that every link in the chain is complete today. In particular:

- A source-mode CI integration is not automatically a runtime integration.
- A fixture or deterministic prototype is not a live hosted world or laboratory.
- A rendered scene is not proof of physical correctness.
- A simulated Gauntlet is not isolated code execution or a security boundary.
- A package's source version is not necessarily its latest published NuGet version.
- A future host or domain connection must remain labelled as future until tested end to end.

When evidence changes, update the owning repository first and then update this shared story.
