---
type: animation
layer: reference
---
# Animation module
Scene `Animation_Main`. Keyframe animation, not frame-by-frame voxel drawing. Keep model editing tools and hand interactions available. Reported Week 8: Animation Manager, clip management, keyframes, playback, scrubbing, interpolation modes, duration/speed/looping, Free Placement transform animation, interactive 3D timeline, clip/settings panels and persistence. Keep [track, group and grid layer concepts](../01-project/architecture.md) distinct. Animation uses layers conceptually; exact layer data/UI semantics need verification.

Workspace: model on central platform; timeline front/below platform; side panels for animation clips/settings; hand menus retained. Hierarchy on right is a prior layout direction. A retractable timeline was proposed; verify final behavior. Keep modeling state separate from animation preview state. Do not accidentally bake preview pose into base model without an explicit action. Return to Modeling or Exit using confirmation flow. Rigging and skeletal animation are exploratory only.
