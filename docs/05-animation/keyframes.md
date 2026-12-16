---
type: animation
layer: reference
---
# Keyframes and transform tracks
Confirmed operations: create, select, duplicate, delete keyframe. Free Placement position, rotation and scale animation confirmed. Keyframes identify object/track and time; store transform values with stable IDs. Exact original time unit, FPS, track/layer structure and default insertion behavior unknown. Choose seconds or frame indices explicitly; keep UI and evaluator consistent. Use local transforms where hierarchy requires it. Evaluate ordered keys; handle zero/one key, coincident times and before/after range deterministically. Rotation interpolation should avoid invalid rotations; quaternion interpolation is a proposal.

Create at current playhead using current selected object pose; duplicate to a distinct valid time or explicitly replace according to documented policy. Delete selected key safely. Step/Linear/Smooth modes covered in playback. Do not claim voxel deformation or rigging support without implementation. Test key editing, exact key pose, in-between pose, persistence, duplicate and delete.
