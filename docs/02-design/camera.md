---
type: design
layer: reference
---
# Camera, tracking origin and comfort
Use XR Origin and tracked HMD camera; head pose comes from OpenXR, not scripted camera movement. Establish room/platform coordinates with a comfortable entry pose facing the main workspace. Use floor-relative origin when supported and handle recentering. Exact original camera transform, rig offsets, near/far planes, room diameter and seated/standing height are unknown.

Proposal: start from package sample XR rig, choose a comfortable standing layout and allow distance interactions for objects outside easy reach. Keep near UI outside clipping plane and do not attach large panels directly to head. Avoid forced camera motion, excessive motion effects and unstable horizons. Rotate the model/platform rather than the user's view. Test menu legibility, reachability and tracking boundaries on Quest 2. Desktop preview camera is not a substitute for headset testing.


## Observed composition
First-person views face the circular pedestal and curved wall, flanked by shelves. Menu floats above the pedestal. Modeling grid is centered forward; animation timeline sits lower in front, with wings angled toward the viewer. Head/view can turn toward the shelf actions. Controller rays point into world-space controls. The desktop editor/simulator overlays are not part of the application UI. Exact camera height, field of view and offsets remain unverified.
