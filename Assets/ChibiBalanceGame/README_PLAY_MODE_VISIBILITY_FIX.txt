CHIBI BALANCE BRAWL — INVISIBLE PLAYERS FIX

What changed:
- SpriteFramePlayer no longer clears the current character when an animation frame is missing.
- Automatic repair reconnects all 8 Idle / 8 Walk / 8 Jump / 8 Hurt frames per character.
- Repaired sprite color alpha, renderer enabled status and sorting order.
- Integrated repair into Apply Combat Upgrade and arena rebuild.
- Gameplay, health bars, combo punches, water/fire skills and scoring remain intact.

INSTALL ON YOUR EXISTING UNITY PROJECT (RECOMMENDED):
1. STOP Play Mode in Unity. Back up the project.
2. Unzip Chibi_Balance_Characters_Visible_Patch.zip.
3. Copy Assets/ChibiBalanceGame/ into YOUR project's Assets/ folder.
4. Overwrite matching scripts — DO NOT create a second Assets folder or duplicate script folder.
5. Let Unity compile. Open Assets/ChibiBalanceGame/Scenes/ChibiBalanceArena.unity.
6. Click Tools > Chibi Balance Game > Fix Invisible Characters (Play Mode).
7. Save the scene and press Play.

IF THE CHARACTERS ARE STILL INVISIBLE:
- Select Player 1 / Animated Sprite in the Hierarchy while playing.
- Check SpriteRenderer > Sprite, Color Alpha, Enabled and Sorting Order.
- Check Console for errors and send a screenshot.

There should be 64 PNG animation frames: 32 for Blue and 32 for Red.
