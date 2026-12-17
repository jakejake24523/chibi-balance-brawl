using UnityEngine;
using UnityEngine.UI;

// Saved UGUI canvas: visible in Edit Mode and updated in Play Mode.
[ExecuteAlways]
public class ChibiCombatHUD : MonoBehaviour
{
    public BalanceGameManager game;
    public Image blueHealth, redHealth;
    public Image blueCombo, redCombo;
    public Image blueSkill, redSkill;
    public Text blueHealthText, redHealthText;
    public Text blueComboText, redComboText;
    public Text blueSkillText, redSkillText;
    public Text matchGoalText;

    private void Update()
    {
        ArenaFighter blue = game != null ? game.blue : null;
        ArenaFighter red = game != null ? game.red : null;
        ShowFighter(blue, blueHealth, blueCombo, blueSkill,
            blueHealthText, blueComboText, blueSkillText, "[G] WATER");
        ShowFighter(red, redHealth, redCombo, redSkill,
            redHealthText, redComboText, redSkillText, "[P] FIRE");
        if (matchGoalText != null && game != null)
            matchGoalText.text = "FIRST TO " + game.pointsToWin + "  /  STAY ON THE BEAM";
    }

    private static void ShowFighter(ArenaFighter player, Image hp, Image combo, Image skill,
        Text hpText, Text comboText, Text skillText, string element)
    {
        float healthPercent = Application.isPlaying && player != null ? player.HealthFraction : 1f;
        int hits = Application.isPlaying && player != null ? player.ComboHits : 0;
        float ready = Application.isPlaying && player != null ? player.SkillReadyFraction : 1f;
        float cd = Application.isPlaying && player != null ? player.SkillCooldownLeft : 0f;

        if (hp != null) hp.fillAmount = healthPercent;
        if (combo != null) combo.fillAmount = hits / 3f;
        if (skill != null) skill.fillAmount = ready;
        float maximum = player != null ? player.maxHealth : 100f;
        if (hpText != null) hpText.text = Mathf.CeilToInt(healthPercent * maximum) + " / " + Mathf.CeilToInt(maximum) + " HP";
        if (comboText != null) comboText.text = "COMBO  " + hits + " / 3" +
            (hits == 3 ? "  MAX!" : "");
        if (skillText != null) skillText.text = element + (cd < .05f ? "  READY!" : "  " + cd.ToString("0.0") + "s");
    }
}
