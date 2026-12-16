---
type: modeling
layer: reference
---
# Undo and redo
Original discussion used IUndoableAction with Undo()/Redo() and UndoRedoManager stacks. Reconstruct as command-based or equivalent. Record committed mutations, not every hover frame. A drag/continuous edit may be one logical action or a documented grouping. Undo reverses model state, redo reapplies; new edits after undo clear redo history. Include necessary prior values for paint, erase, move, rotate, scale, color, deletion and duplicate when implemented. Avoid storing whole scene snapshots for each small edit.

Keep right-forearm Undo/Redo accessible per earlier design. Disable or indicate unavailable actions. Selection-only changes may be excluded if documented. Define module-switch/history behavior; never apply stale commands to another project. Animation edit undo coverage is not confirmed; treat as optional extension. Test repeated edits, collision rejection, undo then new edit, loading and switching projects.
