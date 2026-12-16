---
type: modeling
layer: reference
---
# Modeling tools
| Tool | Behavioral requirement |
|---|---|
| Brush | Paint valid empty cell using active color; direct or distance target; support free target, surface and working-layer modes |
| Eraser | Remove targeted occupied cell, not adjacent empty cell |
| Select | Hover/preview and select occupied cell/object; group selection was planned; verify final semantics |
| Move | Translate selected cells by integer grid delta; free objects use appropriate transforms |
| Rotate | Grid selection rotation in 90-degree increments about defined pivot/axis; free objects may use continuous rotation |
| Scale | Grid scaling by integer factors 1–4 was specified in design; free objects use transform scale |
| Duplicate | Planned; implement as optional unless owner confirms current behavior |

Validate complete operation before mutating; reject collisions/out-of-bounds or use clearly documented rule. Selection highlight should not modify stored voxel colors. Preserve stable object IDs except new duplicates. Each committed edit should be undoable. Tool input must not trigger painting when switching tools or activating UI. Earlier design used RequireFreshPinch and keyboard debug keys 1–6, Space to paint. Debug input is optional and must not interfere with headset input.

Acceptance: paint/erase target correctly; selection persists appropriately; transformations preserve grid alignment and bounds; undo/redo restores previous state; tools also available in animation as appropriate.
