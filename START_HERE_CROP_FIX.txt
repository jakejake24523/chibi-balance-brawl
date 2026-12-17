CHIBI BALANCE BRAWL - RED AND BLUE SPRITE CLEANUP

This ZIP contains the WHOLE supplied asset package with corrected character PNGs,
all original gameplay scripts, background, platform, ball, skill art and documentation.
The source folder was an Assets import package, not a complete Unity project:
it did not contain Packages, ProjectSettings, .meta files or a saved .unity scene.
Your existing Unity project contains your saved scene and monitor layout.

WHAT CHANGED
- Restored 32 Red and 32 Blue character frames using the image generation editor.
- Removed the prominent pink/gray extraction wedges around Red's bow and hair.
- Restored clipped feet/poses, especially in Jump and Hurt frames.
- Exported separate 384x352 transparent PNGs, retaining original paths and names.
- Common horizontal registration and foot baseline (y=290) within each canvas.
- Added a character-only Unity importer: Single sprites, center pivot, 100 PPU,
  Point filtering, Full Rect mesh, no mipmaps, no texture compression.
- Existing gameplay scripts and scene-builder scripts are unchanged.
AI-assisted restoration can slightly change small drawing details.

UPDATE EXISTING GAME (USE THIS INSTEAD OF OLDER REBUILD/UPGRADE INSTRUCTIONS)
1. Stop Play mode and save the scene.
2. Extract this ZIP.
3. Merge the included Assets/ChibiBalanceGame folder into your project's existing
   Assets/ChibiBalanceGame folder, replacing matching files. Do not delete the
   destination folder first. Keep the destination .meta files and saved scenes.
4. Wait for Unity import and compilation.
5. Choose Tools > Chibi Balance Game > Reimport Corrected Character Frames.
6. Open your EXISTING arena scene and test Idle, Walk, Jump and Hurt for both players.

DO NOT run Create or Rebuild Arena just to apply this sprite fix. Also avoid the
older HUD/Zoom/Visibility upgrade menus for this update: those can reset your camera.
The new reimport menu only touches character texture import settings.

FOR A NEW PROJECT ONLY
Import Assets/ChibiBalanceGame, then use the original Create or Rebuild Arena menu.
Set Game view to 1920x1080/16:9 as needed. This package is not a standalone executable.

VALIDATION
All 64 frame files were checked for dimensions, nonempty content, transparent
outer padding, and eight frames in each movement folder. Contact sheets were
reviewed on a light background. Original non-character files were preserved.
The Unity scene has not been compiled or play-tested here; test in your Editor.
