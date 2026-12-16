---
type: system
layer: reference
---
# Local project persistence
Known path: `Application.persistentDataPath/Projects/<projectId>/project.pxp`, JSON, formatVersion=1 in earlier implementation. Known header fields: formatVersion, projectId (GUID N), projectName, savedAtUtc, dimensions (width/height/length concept). Week 8 extended persistence to models, animation clips/keyframes, IDs and transforms. Exact field names and nesting for extended payload not available.

Independent schema proposal: project header + grid dimensions + occupied voxel records + free object records + clips/tracks/keyframes. Version explicitly; preserve stable IDs and local coordinate convention. Use ISO 8601 UTC timestamps. Write to temporary file then replace safely; validate before replacing; preserve prior file if save fails. Store project name as metadata, not path. Handle malformed JSON, unknown version, missing refs, invalid dimensions, duplicate IDs and missing assets gracefully. Avoid storing Unity scene object references directly. Original format compatibility is not required for clean-room experiment unless separately requested.

Save/Model/Exit confirmation flow reported; dirty state must survive failed save; cancel stays in scene; discard explicit. Browser sorted newest first. Test roundtrip, rename, two projects, corrupted file, animation transform roundtrip and scene switch.
