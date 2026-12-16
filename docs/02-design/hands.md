---
type: design
layer: reference
---
# Hands and gloves
Confirmed: Meta Quest 2 hand tracking, custom fingerless gloves, hand menus with Model / Edit / Color buttons and TMP labels. A right-forearm Undo/Redo control arrangement was discussed for retention in animation. The glove appearance is now documented below; exact mesh, material values, attachment offsets and menu layout remain unverified.

## Reconstruction direction
Use XR Hands tracked joints and compatible hand visuals. Fingerless gloves should leave tracked fingers visible, preserve pinch readability and not obscure fingertips. A custom Blender glove mesh may be used if rig/skin binding is compatible; otherwise use a simple visual approximation until verified. Avoid claiming exact original glove design. Do not add a controller mesh when hands are active unless an explicit fallback mode is needed.

Attach menus to stable hand/wrist anchors with readable orientation. Avoid jitter; use smoothing cautiously. Only show/activate controls in appropriate interaction contexts. Preserve Model/Edit/Color labels and provide Undo/Redo access. Verify left/right assignment and show/hide gestures in original before calling them exact. Test hands crossing, tracking loss, occlusion and accidental pinch on UI. Physical interaction should not depend on visual glove mesh colliders.


## V3 glove reference
Owner Blender screenshot shows a fitted dark desaturated blue glove covering palm, wrist and most of each of five fingers. Each fingertip is exposed, warm peach skin; vivid lime-green bands encircle each finger at the opening and a matching narrow cuff wraps the wrist. The mesh has smooth rounded anatomical silhouettes, not voxel cubes, and no visible bulky armor. Preserve the five separate fingers and pinch visibility. Exact topology, bone rig and material values unknown. The simulator recordings show cream-white tracked controller models with thin pointing rays and small hit indicators; these are controller-mode visuals, not the custom glove design. Do not confuse the two or infer that glove rendering on headset was validated. See [glove-blender.jpg](../../references/glove-blender.jpg).
