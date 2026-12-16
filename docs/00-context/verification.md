---
type: policy
layer: reference
---
# Evidence and verification checklist
The documentation is reconstructed from project discussions and Week 8 progress, not an inspection of the current Unity repository or Blender scene; the owner has supplied the original palette reference. No original source is included.

| Item | Status | How to resolve |
|---|---|---|
| Exact colors of final UI, room, gloves, voxel palette | Brand palette confirmed (14 hex values); actual material mapping and voxel swatches remain unverified | Inspector/materials and screenshots |
| Exact font family/asset, weights and point sizes | Verify; TextMeshPro is confirmed | TMP font assets, prefab Inspector |
| Exact room dimensions, camera position, player height, lighting intensity | Verify | Scene transforms and lighting Inspector |
| Panel geometry, positions, all captions and button order | Partially known | Screenshots and hierarchy |
| Gloves mesh, textures, material colors, wrist attachment | V3 appearance observed. Mesh, rig, materials and offsets VERIFY | Hand prefab and Blender screenshots |
| Exact palette swatch count/order and values | Verify | Palette script/prefab |
| Controller and voice support | Earlier concept; not confirmed implemented | Test on headset |
| Actual animation behavior for voxel edits/layers | Verify; transform animation for Free Placement confirmed | Test current build |
| Exact save schema for clips/keyframes | Fields at conceptual level known; serialization details unknown | Inspect sample .pxp offline if owner authorizes |
| ICM skill | CONFIRMED by owner on 2026-12-16 | [RinDig/icm-architect](../../.agents/skills/icm-architect/SKILL.md) recommended by professor |
| APK runtime validation | APK generated; latest USB/ADB trouble; successful latest deployment not established | Device test |

## Owner clarifications on 2026-12-16

| Topic | Evidence and remaining work |
|---|---|
| Animation | Week 8 reports Free Placement position, rotation and scale. Other voxel animation remains VERIFY. |
| Layers | See [distinct concepts](../01-project/architecture.md). Group operations, track organization and editing semantics remain VERIFY. |
| Free Placement | VERIFY exact shape inventory, menus and primitive dimensions. |
| Hands | VERIFY left/right assignment, menu anchors, visibility gestures and pinch thresholds. |
| Navigation | VERIFY how the observed Yes/Cancel transition relates to general dirty-state Save/Discard/Cancel behavior. |
| Timeline | VERIFY chevrons, transport behavior, units, defaults and increments. |

## Screenshot capture plan
Capture entry view, every menu state, project keyboard, modeling full view, left/right hands and forearm controls, brush modes, color palette, hierarchy and transform panels, animation full view, timeline close-up, settings and clips, confirmation dialogs. Capture Blender room and hand mesh separately. Record Inspector values with each screenshot if available. Add files under references/ and update the reference index. Never treat screenshots of generated reconstructions as evidence of original design.


## V3 evidence update
Owner supplied four still images and four MP4 recordings. Sampled video frames (not full continuous playback or audio transcription) support the room composition, glove appearance, angular panel silhouettes, menu copy, shelf actions, grid, animation layout and timeline controls described in V3. These observations supersede earlier generic rounded-panel and unknown-glove descriptions. Actual Unity material hex mapping, font asset, transforms, dimensions, glove rig and exact input semantics remain unknown. Controller simulation visuals do not establish headset functionality. The source recordings are not bundled; contact sheets and original stills are bundled to keep the repository lightweight.
