---
type: system
layer: reference
---
# Quest 2 performance and usability
Target standalone Android VR. Prefer simple geometry, few materials, efficient colliders, shared meshes/materials, pooled previews and bounded updates. Avoid per-frame full hierarchy rebuilds, excessive transparent panels, expensive postprocessing and unbounded voxel GameObjects. Profile actual device; do not invent FPS measurements. Start with a conservative quality setting and measure frame time, draw calls, memory and interaction latency. Test small and larger grids; 64³ logical cells does not imply 262,144 separate scene objects. Use clear feedback and comfortable reach; avoid forced locomotion. Record device results separately from desktop results.
