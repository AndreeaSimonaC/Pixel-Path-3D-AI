# Decision log
| Date | Agent/model | Decision | Evidence or rationale | Status |
|---|---|---|---|---|
| 2026-12-15 | Documentation baseline | Independent reconstruction; modular English docs | Owner requested from-scratch experiment | Baseline |
| 2026-12-15 | Documentation baseline | Owner-confirmed 14-color palette replaces previous examples | Palette reference supplied; exact material mapping unavailable | Verify |

Append new decisions; do not overwrite history.


V3: owner visual references supersede generic visual proposals. Source videos sampled into contact sheets; originals not bundled. No original project files accessed.


## 2026-12-16 documentation restructuring

| Date | Agent/model | Decision | Evidence or rationale | Status |
|---|---|---|---|---|
| 2026-12-16 | Owner and Codex | Use RinDig/icm-architect and keep existing topic paths. Move research logs outside ignored Unity Logs. | Owner approval, no known external consumers and Git ignore check | Approved |
| 2026-12-16 | Owner | Compare structured ICM and broad autonomous generation with configurable budgets. | [Objectives and environment](../docs/07-experiments/setup.md) | Confirmed |
| 2026-12-16 | Owner | Separate working layers, groups and tracks. Restrict confirmed Week 8 animation claims to documented support. | [Clarifications](../docs/00-context/verification.md) | Confirmed |
| 2026-12-16 | Codex | Use a separate matched routing comparison to study ICM effects. | Prompt breadth and intervention differences would confound attribution. | Proposed |
| 2026-12-16 | Owner | Initial runs have no fixed time or interaction caps. Record effort and resource use. | [Evaluation](../docs/07-experiments/evaluation.md) | Confirmed |
| 2026-12-16 | Owner | T15 may freely use shared ICM docs. Non-ICM comparison is optional. Keep model implementations and solutions isolated. | [Run conditions](../docs/07-experiments/setup.md) | Confirmed |
| 2026-12-16 | Owner | Resolve unknown visual and technical details through logged independent assumptions while preserving VERIFY. | [Implementation rules](../docs/00-context/isolation.md) | Confirmed |

2026-12-16 RUN-001 PROPOSAL / VERIFY. Original geometry, input and schema unknown. Use grouped Blender triangle data for low draw counts, cell-local lower corners for integer occupancy, 24 ticks/s and smoothstep with quaternion rotation, 40 history snapshots for rollback. Validate via PathChecks, editor previews and eventually on device. Editor project saves stay within repository for isolation. Monitor memory on dense scenes.

2026-12-16 RUN-001 PROPOSAL / VERIFY. One scene with shared document avoids scene reload losses. World panels use TMP and mesh colliders via custom dispatch (box colliders on polygon controls), with XRI available and XR Hands for joints. A 21 mm pinch trigger and 35 mm release require Quest calibration. Glove ellipsoids approximate joint tracking, with a peach fingertip accent beyond the UI palette. Group tags organize parts independently from grid layers and tracks. Use selected corner pivots, atomic collision rejection, group scale about pivot and per-part keys. Validate using RunScenario plus physical tracking tests. Project history now stores serialized range differences, still incurs full-document comparison. Final editor save root LocalProjects/Path remains inside the experiment across restarts. Blender generated transient meshes and custom grouped triangle JSON for Unity, without changing an existing .blend.

2026-12-16 RUN-001 owner-directed refinement after cc0dbb7, PROPOSAL / VERIFY. Rebuilt in the existing scene with two local prefabs and per-prop pivots for authoring. Blender-to-Unity triangle records retain palette indices. Stylized shader falloff approximates indirect light without relying on bloom. Placement and light intensity are estimates. Validate by comparing editor captures in runs/RUN-001/refinement with all V3 references. Use generated cross sections driven by live finger joints instead of fixed hand poses. Wrist controls use the documented Model/Edit/Color and forearm history arrangement with proposed offsets, smoothing and hide/show behavior. Collapse workspace panels to expose the studio and preserve access to tools. Test rays and data in editor, reserve actual fit, occlusion and comfort for device. A separate refined APK path preserves the prior experiment artifact.
