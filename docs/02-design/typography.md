---
type: design
layer: reference
---
# Typography and text
TextMeshPro is confirmed for VR UI labels. Exact TMP font asset, font family, sizes, line spacing and weights are not known. Use a clean sans-serif TMP asset with clear glyphs; prefer the default imported TMP font as a provisional baseline if no licensed original font is supplied. Do not invent a confirmed font name.

Use consistent hierarchy: module/title text larger, section headings medium, buttons readable, numerical values tabular when available. Ensure readability at intended world-space distance by headset testing; Unity TMP size numbers depend on transform scale and render mode. Avoid relying on pixel font sizes alone. Use adequate contrast and avoid tiny labels, excessive glow and clipping. Earlier keyboard special-key font size was 4 in its script, not a global font size.

Confirmed keyboard labels use words SHIFT, SPACE, BACK, ENTER rather than unsupported Unicode icons. Button labels and captions elsewhere are recorded where known in module documents. All UI copy defaults to English as in the project naming; exact original strings beyond recorded labels need verification.


## Observed text styles
WELCOME!, MY PROJECTS and CHOOSE A NAME are uppercase, centered, bold-looking sans-serif titles. Welcome subtitle is two centered lines, visually italic: “Design your models. / Bring them to life.” GET STARTED is uppercase. Animation Timeline, Clips and Settings use mixed case; numerical timeline labels are small. Physical shelf actions use dark uppercase lettering on light faces. Exact font family remains unknown; visual likeness is a requirement, not a confirmed font name.
