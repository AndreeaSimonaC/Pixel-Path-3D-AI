---
type: policy
layer: reference
---
# Cross-module impact checks

Follow the row for the changed behavior and test the affected boundary. Follow further rows only when the change crosses them.

| Change | Related specifications | Check |
|---|---|---|
| [Navigation](../03-menu/main-menu.md) | [Keyboard](../03-menu/keyboard.md), [browser](../03-menu/browser.md), [flow](../01-project/user-flow.md) | Back returns to origin and only valid projects transition |
| [Grid](../04-modeling/grid.md) | [Tools](../04-modeling/tools.md), [XR](../06-systems/interaction.md), [undo](../04-modeling/undo.md) | Rotated bounds, occupied versus adjacent targets and reversal |
| [Hand input](../06-systems/interaction.md) | [Hands](../02-design/hands.md), [panels](../02-design/panels.md) | Tracking loss and UI selection require fresh input across modules |
| [Free Placement](../04-modeling/placement.md) | [Hierarchy](../04-modeling/colors-hierarchy.md), [keys](../05-animation/keyframes.md), [save](../06-systems/persistence.md) | IDs survive reload and deletion never retargets keys |
| [Timeline](../05-animation/timeline.md) | [Clips](../05-animation/clips.md), [keys](../05-animation/keyframes.md), [playback](../05-animation/playback.md) | Scrub, switch clips and return to editing without baking previews |
| [Persistence](../06-systems/persistence.md) | [Browser](../03-menu/browser.md), [animation](../05-animation/overview.md), [undo](../04-modeling/undo.md) | Failed save preserves dirty state and histories never cross projects |
| [Studio](../02-design/studio.md) | [Camera](../02-design/camera.md), [performance](../06-systems/performance.md), [build](../06-systems/build.md) | Separate desktop evidence from device reach, legibility and performance |
