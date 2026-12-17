CHIBI BALANCE BRAWL - HEALTH / COMBO / DOUBLE JUMP / ELEMENTAL SKILLS
====================================================================
BASED ON: Chibi_Balance_Game_Fixed_Complete.zip

WHAT'S NEW
- BLUE and RED each have 100 HP; health bars are saved in the fixed HUD.
- The existing shove button is now a PUNCH with damage and a 3-hit combo.
  Only punches that CONNECT increase the combo meter.
- Both players can DOUBLE JUMP (press jump again in the air).
- BLUE throws an animated WATER projectile. RED fires a FIRE projectile.
- Every skill has a cooldown bar and READY/seconds indicator.
- Health reaching 0 ends the round like falling off the beam.
- The previous score and YES/NO Play Again system is preserved.
- Health, combo and skill cooldown reset each round; match score persists.
- Water/fire sprites and combo/double-jump/skill effects are included.

CONTROLS (TWO PLAYERS / SAME KEYBOARD)
BLUE:   A,D Move | W Jump / double jump | F Combo punch | G Water skill
RED:    Left/Right arrows Move | Up arrow Jump / double jump
        Right Shift Combo punch | P Fire skill
Y: Play another round (losing player confirmation)
N: End match
R: Start fresh match (outside confirmation)

UPDATE AN ALREADY-WORKING UNITY PROJECT (RECOMMENDED)
1. Exit Play Mode, and make a backup of your Unity project folder.
2. Extract the ZIP.
3. Open its Assets/ChibiBalanceGame folder.
4. MERGE that folder into YOURPROJECT/Assets/ChibiBalanceGame.
   Replace the matching .cs files. DO NOT add a second copy of the folder
   under Assets/Scenes, because duplicate scripts stop Unity from compiling.
5. Open the saved ChibiBalanceArena.unity scene (your existing scene).
6. Wait for Unity to finish compiling. Check Window > General > Console.
7. Menu: Tools > Chibi Balance Game > Apply Combat Upgrade (Current Scene).
8. Save your scene, select Game tab, and press Play.

FOR A BRAND-NEW PROJECT
1. Unity Hub: create a 2D project.
2. Extract Assets/ChibiBalanceGame directly into YOURPROJECT/Assets/.
3. Wait until Unity imports everything with no red errors.
4. Menu: Tools > Chibi Balance Game > Create or Rebuild Arena.
5. The scene is saved at Assets/ChibiBalanceGame/Scenes/ChibiBalanceArena.unity.
6. Press Play and use the keyboard controls above.

IMPORTANT
- In EXISTING projects, use APPLY COMBAT UPGRADE, NOT Create or Rebuild Arena.
  The rebuild command makes a fresh scene and may overwrite modifications.
- The score is awarded once per round when a player falls or reaches 0 HP.
- The YES button restarts only the ROUND unless someone reached 5 points;
  after a match win it starts a new match with score reset.
- The health/combo/cooldown HUD is a SAVED Screen Space Overlay Canvas,
  visible in the Game view even before you hit Play.
- Tested for file layout and script consistency, but not run in Unity Editor.
- Unity 6 / 2D compatible source package; do not copy the included README
  into your scripts folder.
