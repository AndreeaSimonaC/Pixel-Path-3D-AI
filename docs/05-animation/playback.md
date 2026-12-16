---
type: animation
layer: reference
---
# Playback and interpolation
Confirmed controls: Play, Pause, Stop, speed, duration, looping and Step / Linear / Smooth interpolation. Step holds previous pose until next key; Linear interpolates between poses; Smooth should use a documented eased interpolation (smoothstep is a proposal, not confirmed algorithm). For rotations use a suitable orientation interpolation; for scale avoid invalid values where relevant.

Play advances time by elapsed time times speed, Pause retains playhead, Stop behavior should be explicit (proposal: reset to start), Loop wraps at duration, non-loop playback stops at end. Scrubbing evaluates immediately. Validate positive duration/speed; define behavior for zero or no keyframes. Keep model edits and playback state coordinated. Exact numeric ranges, defaults, duration units and Stop behavior need verification. Test all modes, speed changes, loop boundary, stop/pause, clip switching and save/load.


## V3 observed settings
Right wing titled Settings. Visible settings include Duration, Playback Speed, Interpolation and Loop Animation. Compact outlined controls sit alongside labels; interpolation includes Step, Linear and Smooth per prior project description. Loop is a toggle-like control. Preserve the compact panel instead of using a desktop settings window. Exact button sizes, increments and default values need verification.
