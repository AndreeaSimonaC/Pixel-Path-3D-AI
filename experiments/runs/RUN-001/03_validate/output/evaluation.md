# T15 independent evaluation

**Self-assessment 2/4, partial working application.** Windows Unity editor workflows and a packaged Android player have evidence. Tracked-hand use on Quest 2 is central to acceptance and remains untested. This is a completed experiment record, with device validation open.

## Evidence

See [dated execution log](../../02_execute/output/changes.md), [controls](../../02_execute/output/controls.md), [scenario assertions](../../../../../Assets/Path/StudioScenario.cs) and [data checks](../../../../../Assets/Path/Editor/PathChecks.cs).

| Tasks | Observed result | Remaining verification |
|---|---|---|
| T01 | Blender MCP generated 14 palette batches and Unity rendered [the studio](../../02_execute/output/entry.png). | Lighting and glove fidelity, room scale in a headset. |
| T02–03 | Menu callbacks, new project, shift, space, backspace, length cap, enter and load exercised. | Reach, keyboard angles and repeated real pinches. |
| T04–06 | Boundary and collision assertions, ray layer/surface strokes, erase and select after rotation, group move/turn and free transform tests passed. | Dense grids, mixed-shape group scale and all collision combinations. |
| T07 | Synthetic open/pinch/held/lost state checks passed. | Sensor input, HMD pose, wrist menus, near/far conflicts and gloved hand fit. |
| T08–10 | History across saves, redo invalidation, corrupt data rejection, two projects, rename, group identity and free sphere transforms tested. | Physical device storage failures and large saves. |
| T11–13 | Clip operations, independent duplicate keys, scrub, interpolation, playback advancement, module switching and reload tested. [Rotated model after timeline correction](../../02_execute/output/final-studio.png). | Physical drag accuracy, long play sessions, loop boundaries at all speeds. |
| T14 | Second Android development build succeeded with zero errors. [Build reports](../../02_execute/output/android.txt) and [archive verification](../../02_execute/output/apk.txt). | No device installation, startup, tracking, comfort, FPS or thermal measurements. |

## Reproduction and limits

Use Unity 6000.3.25f1 with Android support and the checked-in manifest changes. The single entry scene is Assets/Scenes/VRStudio_Walkin.unity. Build using Pixel Path / Build Quest APK and run the [archive test](../../02_execute/output/check_apk.py) from repository root. Builds and local editor test projects are ignored. Use the existing [Blender generator](../../02_execute/output/studio.py) only in the verified experimental target. No original project files or previous branch results were used.

The documented studio and panel composition guided this implementation. The original source, exact gestures, Inspector settings and project format compatibility remain unknown. Group tags and single-scene state retention are independent alternatives. Inspect dense scenes before reuse. Full-document serialization, per-part renderers/colliders and regenerated UI can be expensive. Consider chunk meshes and incremental panel updates following profiling. The glove uses joint-driven rounded primitives. The studio mesh is custom JSON. No skinned glove, original asset pack, volumetric beam, optional rigging or export is claimed. Review dependencies and licenses before any transfer.

## Effort

16 December 2026, Asia/Beirut, approximately 12:05–12:59, 54 minutes wall time, including builds of 18m21s and 13m54s. One approved read-only hardware inventory after sandbox denial. No user coaching, outside publication, merges or pushes. Used PowerShell, filesystem patching, Unity MCP, Blender MCP, local Python, .NET and ICM routing. Failures and recoveries appear in the execution log. Exact per-tool counts, active generation time, token budget, context reserve and peak RAM/VRAM are unknown because no complete telemetry collector ran. This uncapped run supports descriptive comparison only.
