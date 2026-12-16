---
type: design
layer: reference
---
# World-space panel design
Baseline design: angular chamfered panels, dark teal fill, thin outline using a color from the confirmed palette, pale blue-white TextMeshPro (proposed color assignments), brighter hover/selected feedback. Angular outlines can use sprites/shaders; keep the interface simple. Unity World Space UI or interactable 3D controls should be readable and reachable. Avoid coplanar surfaces and invisible back-facing text.

## Layout
Main menu: contextual navigation panels in the studio, one flow state at a time. Modeling: tools on left; color, hierarchy and transform controls on right; central grid/platform. Hand menus supplement workspace panels. Animation: central model, timeline in front/below platform, side clip and animation settings panels; retain modeling access. Retractable timeline was a discussed design, exact final layout verify.

## Button anatomy and state
Idle, hover, pressed, selected and disabled states; visually distinct selection, no reliance on color alone for essential state. Provide explicit Back and confirmation navigation. Use colliders and XR interactables configured for near/far input. Avoid overlapping hit zones and accidental double activation. Place controls within comfortable reach or support distance interaction. Exact panel positions, corner geometry, sizes, button ordering and sprite assets are unknown; establish reusable prefabs and record chosen measurements. Keep decorative and functional objects separate.


## V3 observed UI geometry (overrides rounded rectangular baseline)
Panels are dark teal, mostly flat polygonal surfaces with angular chamfered corners and a narrow pale icy outline. On tall menu panels the sides step inward/outward around the middle, with magenta accents along middle side edges and bright green accents toward the lower corners. The top and bottom outlines remain pale. The timeline is a wide low central polygon flanked by narrower angled wings; maintain visually joined edges and accent transitions. Buttons are thin pale outlined shapes, mostly rectangular with chamfered corners; icon buttons use simple pale line glyphs. The Welcome action has a greenish fill and a white play triangle. Text is predominantly pale white. Do not replace these shapes with generic rounded cards. The right shelf also carries physical stacked book/block-like actions with pale label faces, dark text, and pink/green/yellow spine colors. Modeling shows SAVE / ANIMATE / EXIT; animation shows SAVE / MODEL / EXIT. Exact material hex assignments are not measured. See [animation-timeline.jpg](../../references/animation-timeline.jpg) and video contact sheets.
