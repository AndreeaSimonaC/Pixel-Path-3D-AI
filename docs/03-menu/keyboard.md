---
type: menu
layer: reference
---
# VR keyboard
Known implementation: VRKeyboard generated rows QWERTYUIOP, ASDFGHJKL, ZXCVBNM, with SHIFT, SPACE, BACK, ENTER. Uppercase default true; SHIFT toggles displayed letters, SPACE inserts a space, BACK deletes last character, ENTER submits. Maximum 40 characters. Original specialKeyWidth=1.5, spaceKeyWidth=1.8, specialKeyFontSize=4 (relative prefab/script values, not world-space dimensions). Original key prefab uses XRSimpleInteractable and TMP label auto-size. onSubmitted is UnityEvent<string>. Keyboard visibility follows projectNamePanel active state (original LateUpdate).

Use a separate keyboard root/prefab to avoid parent panel scaling distorting keys. Earlier labels could disappear from certain viewing angles and buttons initially did not respond; ensure front-facing text, sensible depth and correct interaction event wiring. Use words for special keys to avoid missing Unicode glyphs. Display entered text live; reject empty or whitespace-only name; do not use name directly as filesystem path. Confirm keyboard works with near/far interactions, shift, repeated backspace, max length and single submission. Exact physical placement and dimensions verify.
