---
type: policy
layer: reference
---
# Reconstruction boundaries and editor workflow

## Non-negotiable isolation
Only edit this experimental working directory and its explicitly authorized Unity and Blender files. Never open, edit, delete, copy source from, or connect an MCP server to the original thesis project. Do not overwrite an existing Blender file without permission. Before destructive or external operations request approval. Do not install dependencies or send project data externally without permission. Confirm the active Unity project path and Blender target before MCP changes. Keep generated assets inside this repository. No secrets in commits.

## Workflow
Inspect installed Unity/package versions and available MCP tools; do not assume particular tool names. Read the relevant docs. Plan a small vertical slice, implement, compile, inspect console, test, record evidence, then proceed. Use Blender for physical geometry and Unity for XR/UI. Use deterministic asset paths and avoid duplicating objects on repeated generation. Prefer serial editor operations; wait for imports/compilation. Never claim a headset test you did not run. Do not silently rewrite requirements. Log assumptions and decisions in experiments/decisions.md and outcomes in experiments/results.md.

## Design priorities
Comfortable hand-tracked VR, legible world-space UI, consistent studio using the owner-confirmed palette in [palette](../02-design/palette.md), reversible edits, reliable persistence, Quest 2 performance. Prefer a working simple solution over a beautiful broken one. Preserve functionality across modeling and animation. Use independent architecture; exact original implementation is not required.


## V3 visual priority
Read the complete [design set](../02-design/CONTEXT.md) and [reference guide](../../references/README.md) before constructing visual assets. The V3 observations override older generic design proposals where they conflict: use chamfered angular panels, green perimeter lighting, magenta platform rings, pink shelf strips, and the blue fingerless glove with lime trim. Keep original screenshots separate from generated output. For text-only models use the written descriptions; for image-capable agents inspect bundled references. Do not reproduce simulator overlays.


These rules apply equally to autonomous runs. Only authorized data may reach cloud services. Ask only consequential questions and label defaults.

## Decisions during authorized implementation

Proceed through unresolved visual or technical details using reasonable, reversible independent choices consistent with confirmed requirements and V3 evidence. Record each as an assumption in the active branch's decision log with run ID, unresolved question, chosen default, rationale, impact and validation plan. Leave the original detail marked VERIFY. Required approvals and genuine technical blockers still apply. Never consult another experimental branch for solutions.
