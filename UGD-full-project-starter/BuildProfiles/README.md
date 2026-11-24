# Build Profile Contract

Create the Unity Build Profile in the editor rather than by hand-editing
serialized assets. This folder documents the expected profile so the starter
package can be checked in without generated cache files.

## Required Profile

- Name: `DesktopDevelopment`
- Platform: desktop standalone for the tutor/student machine
- Scene: `RelicRunnerSample` from the Course menu, or the manually constructed `RelicRunner`
- Output folder: `Builds/DesktopDevelopment`
- Development build: enabled during class so console and debugging output stay visible
- Compression/build optimization: default editor settings are acceptable for this course

## Verification

1. Open this project with the editor version in `ProjectSettings/ProjectVersion.txt`.
2. Open the sample or the completed manual scene. Put the selected scene first in the active build scene list.
3. Create the `DesktopDevelopment` Build Profile.
4. Build once locally after the scene can be played.
5. Do not commit `Library/`, `Temp/`, `Logs/`, or `Builds/`.
