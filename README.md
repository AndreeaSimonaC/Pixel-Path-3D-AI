# Pixel Path 3D — independent AI reconstruction
Documentation baseline: 15 December 2026, following Week 8 (8–14 December).

Pixel Path 3D is a hand-tracked VR voxel modeling and keyframe animation studio for Meta Quest 2, inspired by the existing Pixel Path 2D web editor. This repository is a clean-room experiment, not the original thesis project. The documentation describes the original application. See [experimental results](experiments/results.md) for reconstruction progress. No original source code is included.

## Start here
Read AGENTS.md, then docs/01-project/overview.md, user-flow.md and status.md. Read only the relevant module and visual references before implementing a task. The source of truth for uncertain details is docs/00-context/verification.md. The [reference catalog](references/README.md) lists all nine supplied images. Follow the [workspace contract](CONTEXT.md) and [task routes](docs/00-context/index.md).

## Evidence conventions
- **Confirmed:** reported by the owner or established in project progress/context.
- **Baseline design:** a previously discussed design direction, not proof of final appearance.
- **Proposal:** independent reconstruction choice, open to the agent.
- **Verify:** not recoverable precisely without original screenshots, Inspector settings or source files.

Never claim a proposed or unverified detail reproduces the original exactly. Preserve the baseline across model experiments. Use separate working copies and record deviations.

## Scope
Main menu studio, project browser and VR keyboard; voxel modeling and free placement; hand menus and XR interactions; colors, hierarchy and transform tools; persistent projects; animation clips, keyframes, playback and timeline. Export and rigging are exploratory, not confirmed completed features.


## V3 visual update
Includes four original still references and four sampled video contact sheets. See references/README.md and the V3 sections in design and module documents. Exact Inspector values remain unverified.



# CODEX - 54 minutes - first full app results
<img width="1315" height="567" alt="image" src="https://github.com/user-attachments/assets/43ce0ab8-1490-42bc-ae91-7b236d63f878" />
<img width="1360" height="565" alt="image" src="https://github.com/user-attachments/assets/99125ee8-dea2-46de-8a49-f73d3b97defd" />

# CODEX - 24 minutes - one more prompt results
<img width="1387" height="562" alt="image" src="https://github.com/user-attachments/assets/5aad3719-0fd3-4fd9-945c-24eb62983209" />
<img width="1377" height="556" alt="image" src="https://github.com/user-attachments/assets/98f91f60-40d2-48e2-9d3a-1fd35856186c" />
<img width="1311" height="551" alt="image" src="https://github.com/user-attachments/assets/8ca495aa-61ef-40fc-84ef-dc8b7b6d4854" />


