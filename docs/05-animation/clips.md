---
type: animation
layer: reference
---
# Animation clips
Confirmed operations: create, select, rename, duplicate, delete. Store stable clip ID, name, duration, playback speed, looping, interpolation configuration and keyframes/tracks as needed. Exact schema and defaults unknown. Proposal: new clip with sensible positive duration and speed 1; select newly created clip; deep-copy keyframe data on duplicate with new clip ID. Ensure deleting active clip clears or selects a valid fallback. Validate name and duration. Separate clip list UI from data operations. Switching clip resets or clamps playhead predictably. Never lose edits silently. Test independent clips, duplicate isolation, rename, delete, empty state and reload.


## V3 observed panel
Left wing titled Clips. Outlined stacked clip rows, selected name appears pink, with small up/down controls to the right. Lower row of four outlined icons depicts add, edit/pencil, duplicate (overlapping rectangles), and delete (trash). Match the visual layout and provide create/select/rename/duplicate/delete actions.
