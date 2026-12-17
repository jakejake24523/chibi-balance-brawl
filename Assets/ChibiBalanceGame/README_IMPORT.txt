CHIBI BALANCE BRAWL — COMPLETE FIXED PACKAGE
Unity 6.3 2D and Unity UI (uGUI)

WHAT IS FIXED
- The HUD / scores / title are saved UI objects that remain visible before Play.
- Main Camera restored to (0, 0, -10), orthographic size 7.7, all layers visible.
- Ball, platform, players and background made visible again in the Game view.
- Camera + visibility repair runs automatically when applying the HUD / VFX upgrade.
- The game also has its own one-click scene visibility repair command.
- Keeps the walking, jump, landing, idle, shove and hit particle effects.
- Keeps Y/N Play Again, 3-second countdown and previous scoring fix.

UPDATE YOUR EXISTING UNITY PROJECT (PRESERVES YOUR SCENE)
1. STOP Play Mode and back up your Unity project / Assets folder.
2. Extract this ZIP. It contains Assets/ChibiBalanceGame.
3. Copy Assets/ChibiBalanceGame into YOUR_PROJECT/Assets, MERGING with your
   existing ChibiBalanceGame folder and replacing matching files.
4. Do NOT copy a second ChibiBalanceGame folder into Assets/Scenes or create
   a second Scripts folder: duplicate C# classes cause compiler errors.
5. Wait for Unity to compile; open Console and resolve any red errors.
6. Open your existing ChibiBalanceArena scene.
7. With PLAY MODE OFF choose:
   Tools > Chibi Balance Game > Apply HUD, Zoom and VFX (Current Scene)
   This NOW also repairs the camera + missing gameplay sprites.
   ALTERNATIVELY (if your HUD and effects are already set up) choose:
   Tools > Chibi Balance Game > Fix Invisible Players and Platform (Current Scene)
8. Check the Game tab (set aspect ratio to 16:9 if desired). Save the scene.
9. Press Play. You should see two fighters, ball and beam WITH the HUD.

FOR A FRESH 2D PROJECT
1. Extract this ZIP and copy Assets/ChibiBalanceGame to YOUR_PROJECT/Assets.
2. In Unity wait for import / compilation.
3. Tools > Chibi Balance Game > Create or Rebuild Arena.
4. Check Game tab, press Play.

BE CAREFUL: Create or Rebuild Arena REPLACES the existing saved arena scene.
It is NOT needed when repairing the scene in your current Unity project.

CONTROLS
Blue: A/D move, W jump, F shove
Red: Left/Right move, Up jump, Right Shift shove
When a player falls: Y = Play Again, N = No. R = restart after Game Over.

TROUBLESHOOTING
- HUD visible but fighters invisible: STOP Play and run the visibility repair menu.
- If background remains but fighters don't show: inspect Main Camera Position Z
  (must be -10, not 0 or +10), SpriteRenderers and their sorting orders.
- If UnityEngine.UI cannot be found, install 'Unity UI' in Package Manager.
- If there are 'type already defines' errors, remove only DUPLICATE Scripts folders.
- If the Play button is blue, you are in Play Mode; stop before running menu fixes.

NOTE: The package was reviewed structurally but cannot be executed in Unity
here. Test it in your actual Unity Editor.
