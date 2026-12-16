---
type: project
layer: reference
---
# Technology and setup
Confirmed editor: Unity 6000.3.25f1 (Unity 6.3). Target Android / Meta Quest 2. C#, OpenXR, XR Hands, XR Interaction Toolkit, TextMeshPro, Meta Quest support. Earlier Hands Interaction Demo was tested; XR Simple Interactable and later Near-Far interactions were used. Blender creates physical studio assets. Exact package versions/render pipeline need verification; do not arbitrarily mix incompatible XR samples or APIs.

Scenes: `VRStudio_Walkin`, `Modeling_Main`, `Animation_Main`. Use these names or document intentional deviations. Set Android build target, configure OpenXR and hand-tracking features, validate project settings, add scenes to build profile. Keep Unity project Assets, Packages, ProjectSettings and .meta files in Git; ignore Library, Temp, Logs, obj, builds and local IDE caches. Use an independently created project, never the original.

Proposal: use a lightweight render configuration appropriate for standalone VR. Choose pipeline only after checking installed XR support. Keep package manifest and lock file stable for comparisons. Record Blender version, agent, model tag, quantization and context window.


## Experimental baseline inspection on 2026-12-16

ProjectVersion reports Unity 6000.3.25f1. The manifest declares URP 17.3.0 and Input System 1.20.0. OpenXR, XR Hands and XR Interaction Toolkit are absent as direct declarations. Active pipeline, installed dependencies and device configuration still require verification before implementation.
