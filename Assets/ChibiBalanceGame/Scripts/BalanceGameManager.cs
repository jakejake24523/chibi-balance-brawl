using UnityEngine;
using UnityEngine.UI;

// Two-player balance brawl. The defeated player must answer a Play Again prompt
// before the next round begins. The first fighter to 5 points wins the match.
public class BalanceGameManager : MonoBehaviour
{
    public ArenaFighter blue;
    public ArenaFighter red;
    public BalancePlatform2D platform;
    public float fallY = -4.8f;
    public int pointsToWin = 5;
    public Vector2 blueSpawn = new Vector2(-3.30f, 1.56f);
    public Vector2 redSpawn = new Vector2(3.30f, 1.56f);
    public int BlueScore { get { return blueScore; } }
    public int RedScore { get { return redScore; } }

    [Header("Fixed Screen HUD (created by the upgrade tool)")]
    public Text blueScoreHUD;
    public Text redScoreHUD;
    public Text gameTitleHUD;

    private void UpdateScoreHUD()
    {
        if (blueScoreHUD != null) blueScoreHUD.text = "BLUE  " + blueScore;
        if (redScoreHUD != null) redScoreHUD.text = redScore + "  RED";
        if (gameTitleHUD != null) gameTitleHUD.text = "BALANCE BRAWL";
    }

    // During Countdown, physics and fall detection are paused. This prevents the
    // old fall from being scored again immediately after the loser presses YES.
    private enum GamePhase { Countdown, Playing, WaitingForAnswer, GameEnded }
    private GamePhase phase = GamePhase.Countdown;

    [Header("Next Round")]
    [Min(0.5f)] public float countdownSeconds = 3f;
    private float countdownRemaining;
    private bool roundScored;
    private bool blueStartedSafe;
    private bool redStartedSafe;

    private int blueScore;
    private int redScore;
    private bool matchPoint;
    private bool draw;
    private bool pausedByThisManager;
    private string roundText = "PUSH THEM OFF!";
    private string promptText = "";
    private string detailText = "";

    // Existing ArenaFighter stops accepting input while there is a dialog.
    public bool RoundFinished { get { return phase != GamePhase.Playing; } }

    private void Start()
    {
        StartNewMatch();
    }

    private void Update()
    {
        if (phase == GamePhase.WaitingForAnswer)
        {
            // These shortcuts still work when Time.timeScale is zero.
            if (ChibiKeyboard.Pressed(KeyCode.Y)) AcceptReplay();
            else if (ChibiKeyboard.Pressed(KeyCode.N)) DeclineReplay();
            return;
        }

        if (phase == GamePhase.Countdown)
        {
            // This countdown runs in real time even though physics is paused.
            countdownRemaining -= Time.unscaledDeltaTime;
            if (countdownRemaining <= 0f)
            {
                // Never unlock scoring until both characters have REALLY
                // returned to safe spawn positions in the physics world.
                if (!IsSafe(blue) || !IsSafe(red))
                {
                    ResetArena();
                    countdownRemaining = Mathf.Max(0.5f, countdownSeconds);
                    return;
                }

                blueStartedSafe = true;
                redStartedSafe = true;
                phase = GamePhase.Playing;
                ResumeGame();
            }
            return;
        }

        if (ChibiKeyboard.Pressed(KeyCode.R))
        {
            StartNewMatch();
            return;
        }

        if (phase != GamePhase.Playing || roundScored || blue == null || red == null) return;

        // IMPORTANT: use Rigidbody2D.position, not transform.position.
        // A teleported Rigidbody2D can have an old interpolated Transform for
        // part of a frame. Using that Transform re-counts the previous fall.
        bool blueFell = blueStartedSafe && (HasFallen(blue) || blue.IsKnockedOut);
        bool redFell = redStartedSafe && (HasFallen(red) || red.IsKnockedOut);
        if (!blueFell && !redFell) return;

        // Mark the round as over BEFORE changing score or showing the dialog.
        // This guarantees at most one scoring event per completed round.
        roundScored = true;
        phase = GamePhase.WaitingForAnswer;

        draw = blueFell && redFell;
        if (draw)
        {
            roundText = "BOTH PLAYERS FELL!";
            promptText = "PLAY ANOTHER ROUND?";
        }
        else if (blueFell)
        {
            redScore++;
            roundText = blue.IsKnockedOut ? "BLUE KNOCKED OUT - RED WINS!" : "RED WINS THE ROUND!";
            promptText = "BLUE PLAYER, PLAY AGAIN?";
        }
        else
        {
            blueScore++;
            roundText = red.IsKnockedOut ? "RED KNOCKED OUT - BLUE WINS!" : "BLUE WINS THE ROUND!";
            promptText = "RED PLAYER, PLAY AGAIN?";
        }

        matchPoint = blueScore >= pointsToWin || redScore >= pointsToWin;
        if (matchPoint)
        {
            roundText = blueScore >= pointsToWin
                ? "BLUE WINS THE MATCH!" : "RED WINS THE MATCH!";
            promptText = blueScore >= pointsToWin
                ? "RED PLAYER, WANT A REMATCH?" : "BLUE PLAYER, WANT A REMATCH?";
            detailText = "YES starts a NEW match. Scores reset to zero.";
        }
        else
        {
            detailText = "YES starts the next round. Scores are kept.";
        }

        UpdateScoreHUD();
        PauseGame();
    }

    // Read from the Rigidbody, which is authoritative after a teleport.
    private bool HasFallen(ArenaFighter fighter)
    {
        if (fighter == null || fighter.Body == null) return false;
        Vector2 point = fighter.Body.position;
        return point.y < fallY || Mathf.Abs(point.x) > 12f;
    }

    private bool IsSafe(ArenaFighter fighter)
    {
        return fighter != null && fighter.Body != null && !HasFallen(fighter);
    }

    // Called from the UI buttons or Y on the keyboard.
    public void AcceptReplay()
    {
        if (phase != GamePhase.WaitingForAnswer) return;

        if (matchPoint)
        {
            // The first-to-five match already ended. YES starts a fresh match.
            StartNewMatch();
        }
        else
        {
            // Normal round loss or draw: keep the existing score.
            StartRound();
        }
    }

    // Called from the UI buttons or N on the keyboard.
    public void DeclineReplay()
    {
        if (phase != GamePhase.WaitingForAnswer) return;
        phase = GamePhase.GameEnded;
        roundText = "GAME OVER";
        promptText = "MATCH ENDED";
        detailText = "Select NEW MATCH when both players are ready.";
        // The game stays paused, until someone explicitly starts a new match.
    }

    public void StartNewMatch()
    {
        blueScore = 0;
        redScore = 0;
        UpdateScoreHUD();
        StartRound();
    }

    private void StartRound()
    {
        // Score is kept for the next round; it is reset ONLY by StartNewMatch.
        phase = GamePhase.Countdown;
        roundScored = false;
        blueStartedSafe = false;
        redStartedSafe = false;
        matchPoint = false;
        draw = false;
        roundText = "PUSH THEM OFF!";
        promptText = "";
        detailText = "";
        countdownRemaining = Mathf.Max(0.5f, countdownSeconds);
        UpdateScoreHUD();

        // Freeze BEFORE moving rigidbodies and keep frozen through countdown.
        PauseGame();
        ResetArena();
    }

    private void ResetArena()
    {
        // Old water/fire projectiles must never carry over into the next round.
        #if UNITY_2023_1_OR_NEWER
        ChibiElementProjectile[] oldShots = Object.FindObjectsByType<ChibiElementProjectile>(FindObjectsSortMode.None);
#else
        ChibiElementProjectile[] oldShots = Object.FindObjectsOfType<ChibiElementProjectile>();
#endif
        foreach (ChibiElementProjectile shot in oldShots) if (shot != null) Destroy(shot.gameObject);
        if (platform != null) platform.Restore();
        if (blue != null) blue.TeleportTo(blueSpawn, true);
        if (red != null) red.TeleportTo(redSpawn, false);
        Physics2D.SyncTransforms();
    }

    private void PauseGame()
    {
        if (pausedByThisManager) return;
        Time.timeScale = 0f;
        pausedByThisManager = true;
    }

    private void ResumeGame()
    {
        if (!pausedByThisManager) return;
        Time.timeScale = 1f;
        pausedByThisManager = false;
    }

    private void OnDisable()
    {
        // Exiting Play mode or rebuilding the scene should never leave
        // the whole Unity project with Time.timeScale stuck at zero.
        ResumeGame();
    }

    private void OnGUI()
    {
        float sx = Screen.width / 1600f;
        float sy = Screen.height / 900f;
        Matrix4x4 oldMatrix = GUI.matrix;
        Color oldColor = GUI.color;
        GUI.matrix = Matrix4x4.Scale(new Vector3(sx, sy, 1f));

        GUIStyle title = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 27,
            fontStyle = FontStyle.Bold
        };
        title.normal.textColor = new Color(.94f,.96f,1f);

        GUIStyle blueStyle = new GUIStyle(title);
        blueStyle.normal.textColor = new Color(.39f,.69f,1f);
        GUIStyle redStyle = new GUIStyle(title);
        redStyle.normal.textColor = new Color(1f,.45f,.57f);

        GUIStyle small = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 18,
            wordWrap = true
        };
        small.normal.textColor = new Color(.82f,.86f,.95f);

        // The saved Canvas is always visible (even before Play Mode).
        // Keep the original IMGUI as a fallback for scenes not yet upgraded.
        if (blueScoreHUD == null || redScoreHUD == null)
        {
            // Scoreboard remains visible during the question and Game Over.
            GUI.color = new Color(.025f,.032f,.07f,.92f);
            GUI.Box(new Rect(425,20,750,92), GUIContent.none);
            GUI.color = oldColor;
            GUI.Label(new Rect(675,36,250,34), "BALANCE BRAWL", title);
            GUI.Label(new Rect(435,53,260,42), "BLUE  " + blueScore, blueStyle);
            GUI.Label(new Rect(904,53,260,42), redScore + "  RED", redStyle);

            GUI.color = new Color(.025f,.03f,.065f,.82f);
            GUI.Box(new Rect(180,837,1240,42), GUIContent.none);
            GUI.color = oldColor;
            GUI.Label(new Rect(190,843,1220,31),
                "BLUE: A / D MOVE  |  W DOUBLE JUMP  |  F COMBO  |  G WATER      RED: ARROWS  |  UP DOUBLE JUMP  |  R-SHIFT COMBO  |  P FIRE      R RESTART", small);

        }

        if (phase != GamePhase.Playing)
        {
            // Backdrop dims the game while the loser considers their choice.
            GUI.color = new Color(0f,0f,0f,.56f);
            GUI.DrawTexture(new Rect(0,0,1600,900), Texture2D.whiteTexture);
            GUI.color = new Color(.025f,.035f,.09f,.98f);
            GUI.Box(new Rect(403,269,794,378), GUIContent.none);
            GUI.color = oldColor;

            GUIStyle status = new GUIStyle(title) { fontSize = 34 };
            GUIStyle question = new GUIStyle(title) { fontSize = 28 };

            if (phase == GamePhase.Countdown)
            {
                GUI.Label(new Rect(431,310,738,65), "GET READY!", status);
                GUI.Label(new Rect(432,380,736,70),
                    Mathf.CeilToInt(Mathf.Max(0f, countdownRemaining)).ToString(), question);
                GUI.Label(new Rect(445,455,710,38),
                    "Scores are saved. Next round starts after the countdown.", small);
            }
            else
            {
                GUI.Label(new Rect(431,310,738,65), roundText, status);
                GUI.Label(new Rect(432,380,736,55), promptText, question);
                GUI.Label(new Rect(445,445,710,36), detailText, small);

                GUIStyle playButton = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 24,
                    fontStyle = FontStyle.Bold
                };
                playButton.normal.textColor = Color.white;
                playButton.hover.textColor = Color.white;
                playButton.active.textColor = Color.white;

                if (phase == GamePhase.WaitingForAnswer)
                {
                    GUI.color = new Color(.14f,.52f,.44f,1f);
                    if (GUI.Button(new Rect(470,520,300,74), "YES - PLAY AGAIN (Y)", playButton))
                        AcceptReplay();
                    GUI.color = new Color(.57f,.20f,.31f,1f);
                    if (GUI.Button(new Rect(828,520,300,74), "NO - END GAME (N)", playButton))
                        DeclineReplay();
                }
                else
                {
                    GUI.color = new Color(.22f,.43f,.72f,1f);
                    if (GUI.Button(new Rect(620,520,360,74), "NEW MATCH (R)", playButton))
                        StartNewMatch();
                }
            }
            GUI.color = oldColor;
        }
        GUI.matrix = oldMatrix;
        GUI.color = oldColor;
    }
}
