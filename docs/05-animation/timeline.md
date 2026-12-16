---
type: animation
layer: reference
---
# Interactive 3D timeline
Confirmed: timeline scrubbing, playhead and keyframe markers. Prior proposed controls: current frame/time display, Play/Pause/Stop, Loop, Previous/Next, Add/Duplicate/Delete Keyframe; exact final labels/order and Prev/Next implementation verify. Use world-space timeline in front/below central platform, readable from working stance. Clip list and settings are separate panels.

Timeline maps pointer/slider position to clip time, clamps to duration, and updates playhead and model preview. Keyframe marker positions derive from stored time. Distinguish selected markers from playhead. Avoid accidental scrubbing when selecting a key; near/far interaction support. Playback updates UI without triggering user-input callbacks recursively. Use bounded refresh costs. Proposal: current time / duration display and zoom if needed; not confirmed original.

Acceptance: scrub both endpoints and middle; markers align; select/add/duplicate/delete updates view; playback moves playhead; changing duration handles out-of-range keys with explicit policy; empty clip does not crash.


## V3 observed layout and controls
Three connected panels: left Clips wing, wide central Animation Timeline, right Settings wing. Central header has a left chevron, four outlined transport icons (start/previous-style, play, stop, end/next-style), centered title, three outlined keyframe-operation icons and a right chevron. Preserve icon placement; exact transport/chevron semantics should be validated rather than inferred from shapes. The horizontal timeline is a pale cyan-white line with blue tick marks and small numerical labels (example 0.00, 0.50, 1.00, 1.50, 2.00). Pink diamond markers represent keyframes; a pink vertical indicator is visible. A small centered outlined box below displays elapsed time / duration with seconds. Reference shows a later example 4.00s / 4.25s; do not hardcode it. Left/right edges of the wings use pink and green accents. The screenshots are controller/simulator evidence, not proof of headset performance.
