---
type: menu
layer: reference
---
# Project browser
Original ProjectBrowserUI scanned `Application.persistentDataPath/Projects/**/project.pxp`, formatVersion 1, sorted by savedAtUtc descending. Each button shows projectName, original buttonSpacing=0.18 (local units per implementation). XRSimpleInteractable selectEntered opens project by id/name. OpenForModeling/OpenForAnimation chooses scene and sets ProjectSession. Browser root/prefab rebuilt/refreshed on opening; avoid duplicates and handle missing/corrupt files gracefully.

New project identity uses GUID in N format. ProjectSession exposes ProjectId/ProjectName, SetProject(id,name), Clear(), and reset on subsystem registration in original discussion. Persisted projects should be reopenable in either suitable module. Back returns to correct module. Proposal: empty-state text, scroll/pagination if many projects, readable date metadata; exact original browser visual and extra labels unknown. Do not implement a cloud database simply because Pixel Path 2D uses one.
