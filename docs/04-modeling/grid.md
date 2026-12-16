---
type: modeling
layer: reference
---
# Voxel grid
Bounded integer lattice width/height/length, each 1..64. Central grid above circular platform. Separate grid-local integer cells from world positions and platform rotations. Store occupancy and color/material/object membership; do not infer occupancy from rendered meshes. Define consistent axis convention, cell size, origin and bounds. These exact values are independent implementation choices unless original reference is supplied.

Free target, surface target and working-layer brush modes were established in design. Show a target preview and working layer; surface placement targets adjacent empty cell, eraser targets occupied cell inward. Reject out-of-bounds, duplicate and invalid edits. Keep grid aligned when platform rotates. At 64³, avoid a GameObject/collider for every empty cell; optimize occupied geometry and interaction queries. Test edges, corners, rotated platform and saved dimensions.


## Observed visual behavior
[1000071164-frames.jpg](../../references/1000071164-frames.jpg) shows a dark square dotted working grid floating above the concentric pink platform rings, white/blue/green voxel assemblies, and separate green block objects shown at different sizes/orientations. A Unity console photograph includes VoxelGrid: 32 x 32 x 32 and a beam fitted to 1.60 x 1.60 for that example; these are observed example values, not universal constants. Grid and platform remain distinct visual elements.
