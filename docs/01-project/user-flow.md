---
type: project
layer: reference
---
# User flow
## Launch
Enter the VR studio (`VRStudio_Walkin`). See Get Started. Select a module: Modeling or Animation. Modeling offers New Project or Load Project. New Project opens the project name keyboard, then width/height/length steppers and confirmation, then `Modeling_Main`. Load opens My Projects, then the selected saved project. Animation opens a project selection flow and loads `Animation_Main` for an existing model/project. If no model is available, direct user to create one or return to Modeling; exact original message unknown.

## Working
Modeling: select a tool, choose color and placement mode, edit a voxel or free object, select/transform, undo/redo, save. Animation: select/create clip, select object, move playhead, set keyframes and transforms, preview and adjust interpolation/speed/duration/loop. Modeling tools remain accessible. Save project, keep working, switch modules, or exit. If unsaved changes exist, offer save/discard/cancel before navigation (exact wording verify).

## Navigation invariants
Back returns to the preceding appropriate panel; project browser remembers source module. New project dimensions validated before scene transition. Loading should not silently overwrite another project. Preserve identity and project data through module switches. Invalid names or missing files produce a readable error. Export is a proposed future exit path, not a completed feature.
