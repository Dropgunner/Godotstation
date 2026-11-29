# Fidelity Contract: Local Speech Routing

## Source

- Unitystation commit: `c911581e8354958d664b1e32087053ce43638790`
- `UnityProject/Assets/Scripts/US13/Core/Chat/ChatRelay.cs`

`ChatRelay.PropagateChatToClients` routes Local, Action, and Combat messages by each
listener's hearing range and rejects listeners behind walls. The default local range is 14
world units when the listener has no `LocalChatRange` stat. The originator always receives
their own message. Unitystation has additional chat channels and special listeners; this
slice implements only player local speech and does not claim radio, whisper, ghost, or system
channel parity.

## Godot contract

1. The server accepts one-line speech only from an assigned crew peer in a started shift.
2. Speech is limited to 256 characters and is routed by authoritative server positions.
3. A speaker always receives their own speech. Other crew hear it only inside their hearing
   range and with a clear grid line through the station map.
4. Closed wall tiles block speech; an open corridor/door tile does not.
5. Godotstation design choice for shared grid visibility (local speech and examine): when the
   center-to-center sight line crosses an exact grid corner, both blocked orthogonal side tiles
   seal that corner; one open side keeps the line passable. This corner rule is not asserted as
   Unitystation parity.
6. Speech stays on the local channel; it is never broadcast to every peer by default.
7. The UI renders player text without interpreting it as BBCode.
8. While the local speech field has focus, movement keys enter text without moving
   the crew member. After submitting a valid message, the field clears and releases
   focus so normal movement can resume. Invalid text remains available for correction.

## Verification

- Engine tests cover default range boundaries, speaker echo, wall occlusion, an open doorway,
  sealed and open diagonal corners in both directions, a longer diagonal, non-corner boundary
  crossings, and ignored endpoint tiles. `GridLineOfSight` is shared with examine visibility.
- `tools/multiplayer_smoke.sh` verifies two connected crew members each hear each other's
  locally routed speech in addition to role assignment and movement replication.
- A normal-controls check in the exported macOS build covers chat focus and movement;
  automated speech routing does not exercise the input field.
