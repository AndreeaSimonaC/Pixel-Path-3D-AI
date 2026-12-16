---
type: modeling
layer: reference
---
# Free Placement and geometric shapes
Modeling includes geometric shapes and free placement as well as voxels. Free Placement objects can be animated by position, rotation and scale (reported Week 8). Keep stable identifiers, shape/asset references, material/color and local transform data. Exact original shape inventory, menus and primitive dimensions are unknown. Proposal for reconstruction: cube, sphere and cylinder primitives, with extensible shape registry. Do not claim these are the final original list.

Free placement is distinct from integer voxel occupancy; define when snapping applies. Allow select, move, rotate, scale, delete and color change where supported. Prevent accidental selection through UI. Save/load shape identity and transforms. In animation, keyframes reference stable object IDs. Define behavior if object removed while clips reference it; never crash or silently retarget another object.
