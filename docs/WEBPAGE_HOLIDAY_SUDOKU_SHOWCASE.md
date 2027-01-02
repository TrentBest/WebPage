# Holiday Sudoku — WebPage's first featured Experience

## Purpose

Holiday Sudoku is the first featured, directly playable Experience in WebPage's public Workshop journey. It is deliberately familiar at first glance, but the implementation exposes several layers of the Workshop: domain-owned rules, stable semantic identities, seasonal presentation, state-machine-driven group progression, accessible browser interaction, and evidence tied to source.

The visitor path is:

**Workshop front door → Holiday Sudoku winter overture → domain-backed live game → C# deduction lab → source/tests/provenance → wider Workshop**

## Ownership

| Concern | Owner | Current boundary |
|---|---|---|
| Sudoku rules, variants, uniqueness, player entries, candidates, pencil marks, deductions | [Experiences / LogicPuzzles](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/development/src/LogicPuzzles) | Host-independent C# domain |
| C# domain adapter, browser route, and presentation projection | WebPage | Thin adapter over the Experiences source project; no duplicated solver |
| Seasonal skins and browser manifestation | Experiences | Authored in `docs/site/sudoku` |
| Semantic symbol-group update adapter | Experiences + FSM_API | Integer-backed FSM_API adapter; host owns elapsed time and processing-group ticks |
| Story canon, clue authorship, chronology, provenance | StoryBuilder | No StoryBuilder runtime dependency for Sudoku |
| Browser hosting, launchpad, visitor navigation, Pages artifact | WebPage | Stages the Experiences-owned Observatory as static host content |

WebPage does not implement Sudoku rules and does not claim ownership of the game. It consumes the static Observatory site at build time and, in the companion Domain Lab route, references the Experiences C# LogicPuzzles project directly. The adapter maps domain snapshots and immutable deduction history into browser presentation records; candidate calculation and deduction selection remain in Experiences.

## Host integration

The WebPage Pages workflow checks out `TrentBest/TheSingularityWorkshop.Experiences` on `development`, then copies the complete `docs/site` tree into:

```text
TheSingularityWorkshop/wwwroot/experiences/observatory/
```

The WebPage artifact therefore serves:

- Observatory home: `/experiences/observatory/`
- Holiday Sudoku seasonal showcase: `/experiences/observatory/sudoku/`
- Domain-backed live player: `/experiences/observatory/sudoku/play`
- C# deduction Domain Lab: `/experiences/observatory/sudoku/domain/`
- Other Observatory destinations and their relative assets under the same host path

Holiday Sudoku is discoverable from the persistent Workshop navigation, appears first in the manifest-backed Singularity Laboratory gallery, and leads the WebPage Ecosystem launchpad's working-demo sequence. The seasonal static page is the overture/showcase; its staged primary call-to-action enters the Blazor `/play` route, where the actual board is backed by the Experiences C# domain. Neither route depends on the Experiences repository's Pages deployment.

The staging script applies the shared Jazz Hands signature to every copied HTML page, adds a compact host-provenance footer and domain-backed player handoff to the seasonal Sudoku showcase, and restores WebPage-owned Blazor bootstrap shells at `sudoku/play/index.html` and `sudoku/domain/index.html` after replacing the staged Observatory directory. The player shell gives GitHub Pages a real static entrypoint (HTTP page) for the Blazor route instead of relying on the root 404 fallback. Its relative base path works under the `/WebPage/` Pages prefix and the local root host. It gives visitors a direct return link to the Workshop and names the exact Experiences source revision used for the copy. The WebPage root's Page Provenance panel records that exact revision in `build.json` under `externalExperienceSources`, with separate links to both `docs/site` and `src/LogicPuzzles`. The artifact therefore identifies the source of the static exhibit and the C# domain assembly together; it cannot silently claim to represent whatever happens to be on the Experiences branch later.

The staging destination is isolated at `wwwroot/experiences/observatory`. The script verifies that the pre-existing Soldier Field `index.html` has the same SHA-256 before and after staging, and the Pages artifact must still contain `experiences/soldier-field/index.html`.

The ordinary test workflow stages the same Experiences `development` source and runs a Playwright smoke test against the local WebPage host. The smoke test verifies the route, the 81-cell board, seasonal and evergreen skins, and a player symbol entry.

## What the Experience currently demonstrates

- A seasonal 9×9 browser showcase with the winter overture, nine symbol identities, holiday skins, and semantic-group visual cycle.
- A separate Blazor `/play` route that is the operational player game: immutable givens, deterministic uniqueness-verified variants, cell selection, domain-validated symbol entry, erase, reset, new puzzle, conflict feedback, progress, and completion checks.
- Live legal candidates projected from `SudokuGame.CandidatesAt`, plus player-authored pencil marks stored separately by `SudokuPencilMarks`.
- Nine stable symbol identities mapped to seasonal artwork. Seasonal skins change presentation, not puzzle rules.
- A nearest-upcoming-holiday recommendation using the visitor's browser-local calendar, with visible next-occurrence dates and a manual skin override.
- A silent winter overture using the same nine Christmas identities as the puzzle. Enter, Skip, Escape, Replay, focus containment, and reduced-motion behavior keep the scene optional.
- A deterministic semantic-group cycle driven by the integer-backed FSM_API adapter. The host supplies measured elapsed time and ticks the adapter's processing group; the resulting frame membership emphasizes all visible instances of one symbol identity together. This is a visual grouping cue, not a solver hint and not a mutation of puzzle state.
- A Workshop-native board skin authored at runtime through Visualize's typed SVG document model and applied behind the live interactive Blazor cells. GUI semantic trees own the action bar, pulse toggle, and locale selector; the GUI Blazor renderer manifests those controls. The Experiences locale catalogue and numeral-theme catalogue remain separate, so changing interface language does not change the selected numeral alphabet.

## Domain and integration evidence boundaries

The C# domain in `src/LogicPuzzles` is independent of the browser host. It includes validated puzzle definitions, deterministic Sudoku-preserving variants, bounded solution counting/uniqueness checks, player-entry rules, candidate calculation, pencil marks, and an initial explainable deduction capability for naked and hidden singles. The WebPage Domain Lab consumes `SudokuPuzzleDefinition` and `SudokuDeductionSession` from that project. Its deterministic variant, board values, next-deduction explanation, and immutable before/after history all come from the C# domain.

The adapter in `src/LogicPuzzles.FsmApi` maps semantic symbol-group progression to FSM_API's integer-backed nine-state cycle. The live WebPage player configures that adapter over the authoritative `SudokuGame`, supplies measured elapsed time from its host update loop, and ticks the adapter's processing group. The adapter itself creates no timer or scheduler. The player projects the adapter's current frame membership into `fsm-symbol-active` cell presentation; the nine-group cycle is therefore FSM_API-driven in the live route, not merely a tested contract.

The seasonal showcase page retains its JavaScript board as an overture/visual prototype and labels it accordingly. Its staged **Play the domain-backed game** handoff enters WebPage's Blazor `/experiences/observatory/sudoku/play` route. That route owns no parallel board or Sudoku rules: `SudokuPlayerExperienceService` adapts `SudokuGame` for snapshots, candidate lookup, entry, clear, conflict projection, and reset, while `SudokuPencilMarks` stores player annotations independently. A successful entry clears notes for that cell; reset clears all entries and notes; a new puzzle creates another uniqueness-verified deterministic variant. The companion Domain Lab remains a separate, deeper reasoning instrument over `SudokuDeductionSession`, with non-mutating preview, explicit one-step application, and immutable history. Each applied history entry exposes its exact target-cell transition plus before/after filled-cell counts, projected from the domain's immutable board snapshots; the browser does not reconstruct the transition from UI state. The Playwright smoke test asserts those before/after values after applying one deduction. Neither browser route claims a complete solver. The live player uses FSM_API for semantic-group progression, while ordinary cell interaction remains domain-backed Blazor input.

Known gaps remain visible in the Experiences owner documentation: complete solver/search, hint policy, elimination history, difficulty metadata, and persistent browser notes are not complete. The emoji artwork is prototype presentation, not commissioned art or audio.

## StoryBuilder coordination

StoryBuilder owns narrative canon, authored facts, clue wording, chronology, and provenance. Experiences owns puzzle dimensions, constraints, solver, uniqueness proof, player state, and manifestation.

- [StoryBuilder #26](https://github.com/TrentBest/StoryBuilder/issues/26) coordinates the shared diegetic Pages grammar and cross-repository visitor journey.
- [StoryBuilder #16](https://github.com/TrentBest/StoryBuilder/issues/16) remains the later story-to-logic-puzzle export contract. It is not a Sudoku runtime dependency.

The winter overture is a game-specific invitation beneath the shared Observatory/Workshop arrival. It must not replace the repository-wide opening or introduce a second competing root modal.

## Verification and publication

The WebPage artifact must pass:
1. WebPage build and host tests with `WorkshopUseExperiencesSources=true`, which compiles against the exact Experiences development checkout.
2. Playwright verification of the seasonal showcase, the domain-backed player route (81 cells, legal-candidate entry, reset, pencil marks), and the C# Domain Lab (non-mutating deduction lookup, one-step application, exact immutable before/after cell transition and filled-count evidence, and reset).
3. Artifact checks for the Observatory home, seasonal Sudoku page, domain-backed player bootstrap shell, deduction Domain Lab shell, seasonal calendar module, and source-provenance record.
4. CiAi repository/progress contract validation.

Build and artifact validation are not deployment. The WebPage Pages workflow retains its separate manual authorization gate; no deployment is implied by a green build.

When reporting status, always identify the exact WebPage SHA and the exact Experiences source SHA embedded in the artifact. If either workflow is still queued or failing, report that plainly.


## Compact player presentation

The live Blazor player is intentionally a game surface rather than an explanatory page. Its compact toolbar keeps the seed, load, new-game, clear, and expandable theme/pencil-mark settings within reach. The 9×9 board receives the available viewport area; symbol entry sits immediately below it. Explanatory hero copy, navigation banners, the separate inspector column, and persistent technical footers are not part of the player surface. Domain rules and state remain in Experiences; WebPage is only the host and presentation adapter.


## Nine-symbol border cycle and current visual proof

The compact player cycles a soft, color-coded border pulse across all nine symbol groups. Cells containing the same symbol pulse together; the nine groups advance in order over one complete cycle. The cycle can be disabled, its duration adjusted, and its tint overridden. The selected-cell border has an independent color control. Reduced-motion preferences suppress the moving pulse and retain only a quiet static cue.

The settings panel includes the current wwwroot/Images/SudokuSymbolCycle.svg reference. It is an animated nine-by-nine illustration of the same nine-group color sequence, not a substitute for the live board. The Playwright smoke test fetches the SVG from the running host, verifies the pulse controls, and captures the actual Christmas-themed player to the browser-test artifact directory. That screenshot is generated from the built host on each test run rather than maintained as a stale hand-edited image.

The Pages workflow now builds and verifies on pushes but only deploys after a manual workflow_dispatch with deploy=true. A successful push build is not publication authorization.
