---
type: system
layer: reference
---
# XR interactions
Primary input: tracked hands, index/thumb pinch, direct and raycast targeting, working layer. XR Hands and XR Interaction Toolkit with OpenXR; Near-Far XR controls reported Week 8. Use package APIs appropriate to installed versions. Separate input acquisition from editing commands. Validate tracked joints and handle tracking loss.

Pinch state machine: open → fresh pinch → held → release, with hysteresis and tracking-loss reset. Thresholds not known; calibrate in headset. Require fresh pinch after tool switch or UI selection so a held pinch does not paint accidentally. Resolve UI vs world target priority. Direct input uses hand/fingertip target; ray input chooses valid surface/plane and displays preview. Eraser uses inward occupied cell. Do not activate two tools for one gesture. Keep hand menus accessible without stealing all model interaction. Controllers/voice were conceptual alternatives; not verified implementation. Desktop debug input useful for tests but not evidence of hand tracking.
