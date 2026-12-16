---
type: design
layer: reference
---
# Physical VR studio
Confirmed direction: a circular creative studio with a central round modeling platform, neon rings, shelves, plants, books and decorative Blender assets. Lighting from above; a round-room variant was created. The room is the backdrop, while the platform and UI are the functional focal points. Main menu and working modules share a coherent visual identity.

## Reconstruction brief
Build the environment in Blender: circular floor/room shell, central platform, restrained neon accent rings, shelves with books and plants, simple furniture/decor as appropriate. Organize named collections and apply sensible scale/pivots. Keep the center and reach zones unobstructed. Avoid visual clutter behind text. Use simple meshes, shared materials, modest texture sizes. Export assets in a format Unity imports reliably (FBX is a proposal), verify orientation/scale and material assignment. Implement functional world-space UI in Unity, not as static Blender geometry.

## Lighting and materials
Use the owner-confirmed palette in palette.md; dark teal surfaces and blue/pink/green/yellow accents are proposed assignments, not verified original material mappings; top lighting makes the model readable. Neon rings should appear emissive without relying on expensive bloom. Separate decorative emission from light sources. Avoid glaring bright surfaces near the user's eyes. Exact floor, wall, ceiling shapes, dimensions, shelf positions, book colors and light settings are unknown; choose coherent defaults and record them. Do not present generated room as exact replica.


## Owner visual references (V3, supersede generic proposals)
The room is a compact circular studio with a segmented, faceted dark blue/teal wall, near-black floor and ceiling, thin vivid green perimeter rings at floor and ceiling, and a small circular overhead light. The central low circular pedestal has several concentric magenta luminous rings and a blue/cyan top rim. A broad dark dotted square work grid floats above it; a translucent pink/magenta projection or beam appears between platform and workspace. Do not substitute a generic sci-fi room or add bulky furniture. Side shelves hug the wall, have pale blue-gray tops and narrow pink luminous strips along their lower edges. Left shelves include two blocky toy robots (pink seated and gray-blue standing, turquoise rectangular eyes, orange chest plates and antenna caps), books, blocky potted cacti, a dark framed voxel landscape with blue sky, clouds, sun and tree, and hanging green voxel vines. Right shelves feature a yellow voxel duck-like ornament, potted cacti, a stacked white PIXEL PATH 3D logo with pink/green pixel motifs, upright books and vines. Objects are decorative, not editable project voxels. Model these stylized assets in Blender, preserving silhouettes and compositions; exact dimensions and materials remain unverified. Reference: [studio-unity.jpg](../../references/studio-unity.jpg), [shelf-robots.png](../../references/shelf-robots.png), [1000071603-frames.jpg](../../references/1000071603-frames.jpg).
