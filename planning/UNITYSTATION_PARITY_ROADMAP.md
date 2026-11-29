# Unitystation Gameplay Parity Roadmap

## Target

Godotstation is a 2D multiplayer remake of Unitystation, itself a Space Station 13
experience. A successful playtest must feel like a shared station shift: players join a
round, take crew roles, move around a station, communicate, manipulate people and objects
through SS13-style interactions, operate job-relevant station systems, and experience the
round consequences together. A map with movable avatars is a prerequisite, not a playable
SS13 loop or a parity milestone.

“Parity” means matching the observable rules and player loop of the selected Unitystation
systems, with a fidelity contract and tests for each one. It does not mean copying Unity
implementation structure into Godot. Before behavior is implemented, record the exact
upstream source path and commit and the Godot contract clauses that describe it. Resolve
ambiguous behavior from source rather than inventing a substitute objective.

## Upstream behavior anchors

These references are pinned to Unitystation commit
[`c911581e8354958d664b1e32087053ce43638790`](https://github.com/unitystation/unitystation/tree/c911581e8354958d664b1e32087053ce43638790):

- [GUI_PlayerJobs.cs](https://github.com/unitystation/unitystation/blob/c911581e8354958d664b1e32087053ce43638790/UnityProject/Assets/Scripts/US13/UI/Systems/Jobs/GUI_PlayerJobs.cs)
  lets a player request a job, waits for the server response/spawn, and surfaces job
  request failures such as a filled position or a round that is not ready.
- [HandApply.cs](https://github.com/unitystation/unitystation/blob/c911581e8354958d664b1e32087053ce43638790/UnityProject/Assets/Scripts/US13/Core/Input%20System/InteractionV2/Interactions/HandApply.cs)
  defines a click as applying the active-hand item (or an empty hand) to the target, carrying
  intent, active hand slot, target body part, and alt-click state. The existing Godot
  interaction fidelity contracts cover several of these rules, but the multiplayer
  playtest does not yet connect them to shared-world entities.
- [ChatRelay.cs](https://github.com/unitystation/unitystation/blob/c911581e8354958d664b1e32087053ce43638790/UnityProject/Assets/Scripts/US13/Core/Chat/ChatRelay.cs)
  routes local speech according to player distance and wall line-of-sight, with distinct
  chat channels. A multiplayer station without in-world communication misses a core social
  part of the experience.
- The [Unitystation multiplayer test guide](https://github.com/unitystation/unitystation/wiki/Building-And-Testing)
  describes testing two instances and exercising chat, combat, dropping items, opening
  objects, and movement.

These are starting anchors, not a complete inventory of Unitystation. Each milestone must
trace additional upstream systems it actually implements.

## Current state

- Waves 1–8 provide headless movement, interaction, inventory, atmospherics, presentation,
  and a small offline objective round.
- Wave 9 adds a station-shaped map, crew avatars, movement, and LAN host/join with
  server-resolved position updates.
- Integrated Wave 9 slices now cover server-gated role spawn, local speech, a shared wrench/cart,
  metal pickup and timed girder plating, Engineer equipment/access, and client click targets
  driven by replicated entity state. The power loop adds an Engineer fuel/generator/storage/APC
  lamp failure-and-recovery task, verified by a two-peer smoke. It is an isolated playtest model,
  not a station grid or source-game rate model. A P4 survival slice adds tgstation health and
  stat, harm-intent wrench attacks, crit and death restrictions, and bruise pack recovery, with
  crew bodies in the shared entity model. Dead players can leave the body as a ghost that passes
  through walls, is hidden from the living, and hears from where it watches. Mode-driven round
  outcome/report, revival,
  broader inventory/intent, full machinery parity, and a two-person ordinary-controls gate remain
  open. The [bounded SS13 source comparison](SS13_ESSENCE_REA.md) uses tgstation as the gameplay
  criterion and Unitystation as the porting bridge.

## Delivery workflow and outcome ledger

1. Merge a dependent PR chain in order and verify each merge. Build one app from the
   integrated code commit before starting the next feature slice. Open PRs are not delivery.
2. Exercise the player path with ordinary controls as well as automated checks: two people
   join, move, speak, pick up equipment, complete an Engineer task, see the shared result,
   and end or restart. Log observed bugs, then fix the narrow architecture boundary they expose.
3. Use .NET tests to prove rules, a two-client smoke to prove transport, and the exported app
   to assess playability. Jev is for a remaining bounded decision only. Review new subsystem
   boundaries more deeply than mechanical edits.
4. Record the integrated build, new player action, full-round gate, and playtest bugs here.

| Outcome | Current evidence | Status |
| --- | --- | --- |
| Integrated build | `c1d2b64dc77ce4fb1f276ca782714a7b903c43d1` exported as `/private/tmp/Godotstation-Integrated-c1d2b64-Playtest.app`; universal runtime bundle passed headless startup. | Built; manual full-round gate open |
| New player action | Wrench/cart and construction interactions remain; Engineer can also fuel/start a generator, enable storage output, observe APC lamp outage, and recover power. Two-peer smoke passed. | Integrated in PRs #32 and #37; ordinary-control two-player path unverified |
| Full round | Host can start, end, and restart a shared shift; Engineer can plate a girder, access the engineering airlock, and complete the scripted power failure/recovery loop. Crew can be incapacitated, killed, and treated. End sends both peers a fact-only report of tracked crew condition and station state. | **Open:** no mode-specific outcome/report, ghost/revival path, full power grid or machinery parity, or two-person ordinary-controls pass |
| Survival path | Crew bodies replicate health and stat. Harm-intent wrench hits (5 brute, 0.8 s cooldown) cause soft crit at 0, hard crit at −30, and death at −100. Crit blocks hands, movement and speech according to source traits. Bruise packs in Medical heal 40 brute. 26 new rule and shared-world tests pass (294 total), and the `--health` two-peer smoke passed in CI on commit `2211e65`. | Implemented in PR #55; two-peer smoke passed; ordinary-controls pass open |
| Ghost observation | A dead player's first movement input leaves the body. The ghost crosses walls, is drawn only for the dead, hears speech in range through walls, and speaks only to the dead. Lying bodies no longer block movement. 7 new tests pass, and the `--ghost` two-peer smoke passed in CI. | Merged in PR #56; ordinary-controls pass open |
| Examine | Shift-click describes objects and crew to the examiner in tgstation's wording, including bruising and condition. It needs sight, not reach or hands. 7 new tests pass, and the `--examine` two-peer smoke passed in CI. | Merged in PR #57; ordinary-controls pass open |
| Pulling | Ctrl-click pulls an adjacent crew member or loose cart, which then follows one tile behind. A casualty can be dragged to Medical. The pull breaks by distance, incapacitation or anchoring. 9 new tests pass, and the `--pull` two-peer smoke passed in CI. | Merged in PR #58; ordinary-controls pass open |
| Playtest build | A `Playtest build` workflow exports Linux, Windows and macOS debug builds on every push to `main`, runs two-client checks against the exported Linux game, and uploads the builds as artifacts. [`PLAYTEST_CHECKLIST.md`](PLAYTEST_CHECKLIST.md) lists the twelve steps of the hands-on round. | Merged in PR #59; the first workflow run exported all three builds and passed the two-client checks on the exported Linux game. The Windows and macOS builds are exported but not launched by CI |
| CPR | On help intent with an empty hand, a player gives a collapsed crew member CPR: 3 seconds, then 0.8-second repeats, each healing up to 7 oxygen loss. It keeps an unconscious casualty from suffocating but does not heal brute damage. 5 new tests pass. | Merged in PR #60; no two-peer smoke of its own |
| Unarmed attacks | On harm intent with an empty hand, a player punches a standing crew member for 5 to 10 brute with a 10% base miss chance, or kicks a collapsed one for 7 to 15 without missing. 7 new tests pass. | Merged in PR #61; no two-peer smoke of its own |
| Shoving | On disarm intent with an empty hand, a player shoves a crew member back one tile, or knocks them down for 2 seconds if something is in the way. A downed target drops what they hold, and a shoved target cannot be missed by a punch for 3 seconds. 7 new tests pass, and a `--shove` two-peer smoke is in CI. | Implemented on `claude/vibrant-ride-w5fio7`; see the pull request for the CI result |
| Bugs found during play | A client could click stale construction targets; the HUD covered the station after spawn. | Fixed in PRs #32 and #33; repeat human playtest needed |

### Integrated baseline recheck — 2026-11-29

On macOS, integrated `main` commit `3e045ef84d1c60d5f0af13d9ede6cc892c8b7b78`
passed `tools/preflight.sh` with .NET SDK 10.0.404: build passed and 344 tests
passed, with 7 skipped. Godot 4.4.1 Mono two-client smokes passed for movement,
local chat and role spawning; the Engineer power outage and recovery; and round
end and restart. These scripted scenarios do not establish ordinary-controls
playability. No new player action was added and no new hands-on playtest or
playtest bug was recorded. The two-person full-round gate remains open.
The macOS debug app was exported to `/private/tmp/Godotstation-3e045ef-Playtest.app`
and passed the export script's headless startup check. Godot logged the previously
observed temporary publish-directory cleanup exception during export; the script
completed successfully. The app has not been exercised by two people.

### Playtest HUD and chat — work in progress, 2026-11-29

An ordinary-controls single-client check at 1152 × 676 exposed two problems:
the HUD extended below the window, hiding chat, and typing a movement key in
chat also moved the character. This branch puts the loadout and instructions in
a scrollable area, retains chat and round controls outside it, and suppresses
movement while speech is being edited. A macOS debug export of the branch's
working tree showed the controls and scrollable instructions; holding W typed
without movement, and submitting the message cleared the field and restored
movement. Preflight passed (344 tests, 7 skipped), as did the movement/chat
two-client smoke. This is not an integrated build or a two-person full-round
playtest; the full-round gate remains open. Godot again logged the export
cleanup exception described above.

### Shared visibility correction — work in progress, 2026-11-29

Code review and unit tests exposed that the grid visibility check could pass
speech through a sealed diagonal corner and skip a wall intersected by a
non-diagonal line. The branch corrects cell traversal for both speech and
examine visibility; its corner rule is a port design choice, not verified
Unitystation parity. The compiler and unit suite passed: 355 passed, 7 skipped.
No new player action was added, and no playtest was run for this correction;
the integrated build and full-round gate remain as recorded above.

The export script now uses the tracked game solution, creates a
temporary unsigned debug preset only when no local preset exists, refuses to overwrite an
existing app, and validates the universal C# bundle with a headless startup. Godot still reports
a temporary publish-directory cleanup exception after writing the app. The repository's test
project targets .NET 10; the installed .NET 8 SDK cannot run that target directly. A temporary
retarget ran 255 tests successfully with 8 skipped, then restored the project file. These
environment and exporter limitations remain visible; the manual full-round gate is still open.

## Dependency-ordered milestones

### P0 — Shared shift lifecycle and crew roles

Connect lobby, server-owned round start, job preference/assignment, spawn, late join,
disconnect cleanup, round end, and restart for multiple peers. Job requests and capacity
must be authoritative; clients must receive clear rejection and state updates. Keep the
existing offline round as a separate development path until the shared path replaces it.

**Exit evidence:** two clients select/request roles, see server-confirmed roles and distinct
spawns, handle a full role or not-ready rejection, and can finish/reset the same round without
relaunching. Tests prove assignment/capacity and lifecycle transitions.

**Completed slices:** host-controlled pre-round/start gate, authoritative spawn gating,
and a host-driven end/restart that resets the shared world while clients stay connected
are covered by [`FidelityContract_SharedRoundStart.md`](FidelityContract_SharedRoundStart.md).
A fact-only report of the tracked prototype state is covered by
[`FidelityContract_RoundEndReport.md`](FidelityContract_RoundEndReport.md). Mode-driven
outcomes, sourced objective/antagonist reports, and manual full-round evidence remain open.

### P1 — Shared-world speech and social feedback

Add server-routed in-world speech and action feedback. Start with local speech range and
wall/door line-of-sight, sourced from `ChatRelay`; keep channel identity explicit so radio,
system, combat, and action messages can be added without treating all text as global chat.

**Exit evidence:** two clients can speak; a nearby unobstructed crew member hears it, a
distant or wall-separated crew member does not, and both can see appropriate action/system
feedback. Deterministic tests cover routing boundaries.

**Completed slice:** local player speech now routes by the source-backed 14-tile default
hearing range and station-wall line of sight under
[`FidelityContract_LocalSpeech.md`](FidelityContract_LocalSpeech.md). Radios, whispers,
ghost listeners, and Action/Combat channel integration remain open.

### P2 — SS13 interaction loop in the shared world

Connect the canonical interaction dispatcher, intent, active hand, inventory, reach checks,
and replicated world entities to the multiplayer frontend. Implement the sourced click path:
active-hand item or empty hand applied to a target; preserve first-interactable and held-item
ordering; reject unauthorized or out-of-range client commands on the server. Add pickup,
drop, examine/alt-click, and at least one useful station object interaction.

**Exit evidence:** two clients observe the same item ownership and object state; tests prove
ownership, reach, intent/handler ordering, and rejection of forged client state. A playtester
can pick up and use a tool on a nearby station object.

**Implemented slice in `codex/wave9-shared-interactions`:** the shared wrench now moves through
the engine `InventorySystem` into real left/right hand slots. Tab switches the active hand; tool
use and Q-drop consult that selected slot. The common interaction dispatcher, authoritative peer
position, reach and wall checks, and replicated snapshots remain in the path. Headless domain
tests cover slot ownership, inactive-hand rejection, drop/recovery, range, obstruction, and
disconnect cleanup. The existing two-client runtime smoke verifies shared request and snapshot
replication. A separate construction slice now uses two shared metal sheets and four seconds of
server progress to plate a girder. These are interaction foundations and one construction task,
not a complete inventory or playable SS13 round. Shift-click examine is covered by
[`FidelityContract_Examine.md`](FidelityContract_Examine.md) and ctrl-click pulling by
[`FidelityContract_Pulling.md`](FidelityContract_Pulling.md). Inventory UI/storage, broader
intent behavior, alt-click, and full upstream anchor rules remain open.

### P3 — One complete crew job loop

Choose one real Unitystation job and follow its source-backed responsibilities, equipment,
access, and station machinery through a complete task. Prefer an engineering/power or
atmospherics loop only after tracing the actual upstream machine and job behavior. Do not use
the current generic wrench-relay objective as a stand-in for Unitystation gameplay.

**Exit evidence:** a selected role spawns with the right access/equipment; players use real
station objects and the existing engine systems; shared state changes are visible and
recoverable; tests cover the domain outcome; a two-client playtest can complete the task.

**Implemented slices:** the playtest has a source-grounded girder-plating task: pick up two
metal sheets, hold them in the active hand for a four-second server action, and replicate the
resulting wall to both clients. The Engineer spawn also receives the nine source-mapped named
slots and ID clearances; an Assistant cannot open the shared engineering airlock, while an
Engineer with Engine clearance can. This establishes role equipment and one access-controlled
station object, but does not close P3: functional tool/equipment behavior, power machinery,
broader construction, and a complete engineering objective remain open. See [Fidelity Contract:
Girder Plating](FidelityContract_GirderPlating.md) and [Fidelity Contract: Engineer Loadout and
Engineering Airlock](FidelityContract_EngineerLoadoutAccess.md). The shared power
failure-and-recovery slice is already integrated (see the outcome ledger). The next
change should address a concrete failure observed in the ordinary-controls full-round
playtest, rather than assume another task is the current blocker.

### P4 — Survival, incapacitation, and recovery

Connect health/status changes, harm/disarm/grab/help intent outcomes, death, ghost
observation, and any recovery path that the traced Unitystation mode provides. Keep all
outcomes server authoritative and preserve the existing interaction contracts.

**Exit evidence:** two clients can trigger and observe sourced outcomes; dead/ghost players
cannot act on the physical world; tests cover state transitions and interaction restrictions.

**Implemented slice:** [`FidelityContract_CrewHealth.md`](FidelityContract_CrewHealth.md)
ports the tgstation stat ladder, crit breathing, `set_stat` traits, wrench force, melee
cooldown, and bruise pack. Clicks now carry the selected intent (keys 1–4), and crew bodies
are shared entities that can be targeted. A second slice adds ghost observation for the dead
and makes lying bodies passable. Revival, limbs and wounds, and disarm/grab outcomes remain open. The two-peer `--health` smoke passed in CI.

### P5 — Round identity and replayable social chaos

Add the selected round mode's crew/antagonist or other role objectives, round announcements,
and end conditions based on Unitystation source. Then expand jobs, departments, station
systems, and content by source-backed slices. This is where the project moves beyond one
job-specific vertical slice toward broader feature parity.

**Exit evidence:** a complete multiplayer round starts from the lobby, supports its sourced
roles and objectives, reaches a valid round outcome, and resets cleanly. Maintain a published
parity matrix for each system rather than declaring parity from one successful build.

## Playtest gate for calling the game playable

A build qualifies as an SS13-style multiplayer playtest only when two separate clients can:

1. Join one shared round, choose/request crew roles, and spawn into a recognizable 2D station.
2. Move and communicate in-world with appropriate local audibility.
3. Pick up and use an item on a world object using sourced intent, reach, and hand rules.
4. Participate in at least one source-backed job task that changes shared station state.
5. Observe the result of their actions, including a meaningful failure/incapacitation path,
   and finish or restart the round. *(Failure path implemented: harm-intent injury, crit, death,
   and bruise pack recovery, with a passing two-peer smoke. Ordinary-controls evidence pending.)*

Every item needs deterministic engine/network tests plus a documented two-client smoke path.
An exported app is a delivery artifact; it is not evidence of gameplay parity by itself.
