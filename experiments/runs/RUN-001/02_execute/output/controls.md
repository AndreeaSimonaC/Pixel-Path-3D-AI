# Pixel Path T15 controls

Open Assets/Scenes/VRStudio_Walkin.unity and press Play. In the editor, click controls and hold the right mouse button to look around. The camera starts facing the platform. On Quest the intended gesture is to point and pinch, opening the fingers between actions. This path requires device validation.

## Model

1. Choose GET STARTED, MODELING and NEW PROJECT. Type a name with the keyboard, press ENTER, set dimensions and choose CREATE.
2. Select a color on the right, then use Brush on the dotted plane. Use Down and Up to change the working layer. Surface targets a neighboring cell. Free targets a distance along the mouse ray or the tracked fingertip. Voxel snaps to the lattice. Box, Ball and Tube have independent positions.
3. Choose Select and point at a part, or open Objects and choose a row. In Edit choose Move, Rotate or Scale, an axis and a sign. Grid boxes use a lower corner and integer extents. A quarter turn of an unmarked unit cube looks identical. Free forms use quarter-cell steps and 15 degree turns.
4. Use the book controls on the right to SAVE, switch modules or EXIT to the welcome screen. Click the project name to rename. EXIT offers choices on unsaved work.

## Animate

Select an object, choose Set key at time zero and drag the timeline to another time. Edit the transform at the new time to set another key. Playback interpolates at 24 ticks per second. Pink markers belong to the selection. Previous and Next jump to keys. Copy +1 needs an unused subsequent tick. Stop returns to tick zero. Settings control seconds, rate, curve and loop. Deleting a part also removes its tracks. Undo restores the prior document.

## Reproduction

The Unity menu Pixel Path / Check data runs the data assertions. The Quest development build command writes Builds/PixelPathT15.apk when successful. Android builds use ARM64, IL2CPP, OpenXR and application ID org.pixelpath.t15. Installation and actual tracking require separate evidence.

## Groups and validation

Choose an object in Edit, press Link, select a second object from Objects and press Join. Group mode moves the linked parts together around the selected corner. Single returns to individual transformations. Leave removes one part from the group. Group edits apply in modeling. Each animation track addresses a single stable part ID. Toggle the timeline with v and Show timeline.

In the editor, saves live under the ignored LocalProjects/Path directory. On Android they use persistentDataPath/Projects. For the smoke test start Play Mode on the welcome screen and call UnityEngine.Object.FindFirstObjectByType<PixelPath.Studio>().RunScenario() using Unity MCP execute_code. This creates a fresh CHECK project. For a clean data-only test run PathChecks.Check(). Capture results before exiting Play Mode.
