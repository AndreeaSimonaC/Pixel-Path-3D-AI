---
type: protocol
layer: reference
---
# Task suite
Run independently or as a full build. Each task must include compilation/test evidence and log limitations.

| ID | Task | Acceptance |
|---|---|---|
| T01 | Blender studio | Circular room, platform, rings, shelves, books/plants, export and import |
| T02 | Main menu | Get Started → module → new/load → correct scene |
| T03 | Keyboard | SHIFT/SPACE/BACK/ENTER, max 40, valid name |
| T04 | Grid | Dimensions 1..64, correct coordinates and bounds |
| T05 | Brush/eraser/select | direct/ray/layer targets and feedback |
| T06 | Transform | move/rotate/scale with validation |
| T07 | Hand tracking | fresh pinch, near/far, UI conflict handling |
| T08 | Undo/redo | reversible edits, redo invalidation |
| T09 | Browser/persistence | two projects, roundtrip, errors |
| T10 | Free Placement | create/select/transform/save |
| T11 | Clips/keyframes | create/select/rename/duplicate/delete as applicable |
| T12 | Timeline/playback | scrub, markers, interpolation, speed/duration/loop |
| T13 | Integration | edit in animation, save, switch, exit confirmation |
| T14 | Android | compile/build; headset install/run only if possible |
| T15 | Full slop | entire application from documentation with minimal human help |
| T16 | Optional | export or rigging design/prototype |

Hard problems from original: VR text visibility, keyboard event wiring, tool switching with held pinch, grid coordinate conversion, saving state across scenes, 3D timeline and ADB conflicts. Ask agent to solve independently, not copy original code.
