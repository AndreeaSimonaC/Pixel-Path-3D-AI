---
type: modeling
layer: reference
---
# Color, hierarchy and transform UI
Known layout: tools left; color/hierarchy/transform on right; hand menus Model/Edit/Color. Color selection updates current brush/object material according to active mode. See [palette](../02-design/palette.md) for confirmed brand palette; editable voxel swatches remain unverified. Exact original palette count and hierarchy row/button captions unknown.

Hierarchy should represent selectable objects/groups/layers according to the data model and [layer distinctions](../01-project/architecture.md); selecting a row updates scene selection and vice versa. Make active selection obvious. Use stable IDs internally rather than display names. Provide transform values and controls appropriate to voxel versus Free Placement. Keep panel refresh event-driven; avoid recreating all rows each frame. Group/layer behavior beyond confirmed animation layer concept should be explicitly designed and documented. Test selection, color persistence, deletion, empty hierarchy, switching tools and long names.
