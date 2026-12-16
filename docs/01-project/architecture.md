---
type: project
layer: reference
---
# Architecture requirements
Use clear ownership boundaries: persistent project/session state, model data, rendering, XR input, tool operations, UI state, animation data and playback, persistence. This is a behavioral reference, not a request to reproduce every original class.

Original identifiers discussed: ProjectSession, ProjectSettings, NewProjectSetup, MenuNavigation, ProjectBrowserUI, VRKeyboard, NumberStepper, UndoRedoManager, XRBrushInput, XRSelectInput, XREraserInput. Animation Manager was reported in Week 8. Proposed XRMoveInput/XRRotateInput/XRScaleInput names are not evidence of final files.

Keep logical grid coordinates distinct from world-space poses. Stable IDs identify models/free objects across save/load and keyframes. UI sends commands rather than owning data. Track dirty state and tool selection explicitly. Prefer command-based undo for reversible model operations. Playback evaluates transforms from clip data; editing and preview must not fight over the same state. Test data operations without headset where feasible.

Original implementation may differ. The agent may choose different class names and algorithms if observable behavior is preserved and decisions documented.

## Owner-confirmed distinctions

A working grid layer constrains spatial editing. Hierarchy groups organize objects. Animation tracks associate time-varying data with targets. Keep the three concepts distinct. Their exact UI, grouping rules and serialization remain VERIFY.
