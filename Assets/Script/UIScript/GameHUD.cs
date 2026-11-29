using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Put this on the Canvas (or any object) and drag the UI elements into the fields.
public class GameHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] ShowerController shower;

    [Header("Top texts")]
    [SerializeField] TMP_Text timerText;
    [SerializeField] TMP_Text quotaText;

    [Header("Upgrade counters (put each next to its own icon)")]
    [SerializeField] TMP_Text speedText;
    [SerializeField] TMP_Text slotText;
    [SerializeField] TMP_Text strengthText;
    [SerializeField] Color maxColor = new(1f, 0.85f, 0.2f);   // color used when an upgrade is maxed

    [Header("One slider per slot, in slot order (5)")]
    [SerializeField] Slider[] slotSliders;

    Color normalColor;

    void Start()
    {
        if (speedText != null) normalColor = speedText.color;
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || shower == null) return;

        // Timer (mm:ss)
        if (timerText != null)
        {
            int total = Mathf.CeilToInt(gm.TimeRemaining);
            timerText.text = $"{total / 60:00}:{total % 60:00}";
        }

        // Quota
        if (quotaText != null)
            quotaText.text = $"Cleansed: {gm.CleansedCount} / {gm.Quota}";

        // Upgrades: pickup count, or MAX once the upgrade can't go higher
        ShowUpgrade(speedText, shower.SpeedUpgrades, shower.IsSpeedMaxed);
        ShowUpgrade(slotText, shower.SlotUpgrades, shower.IsSlotsMaxed);
        ShowUpgrade(strengthText, shower.StrengthUpgrades, shower.IsStrengthMaxed);

        // Cleaning progress per slot; unlocked slots are shown, locked ones are hidden
        for (int i = 0; i < slotSliders.Length; i++)
        {
            if (slotSliders[i] == null) continue;

            bool unlocked = i < shower.Capacity;
            if (slotSliders[i].gameObject.activeSelf != unlocked)
                slotSliders[i].gameObject.SetActive(unlocked);

            if (unlocked)
                slotSliders[i].value = shower.GetSlotProgress(i);   // 0 when empty, fills to 1 as they're cleansed
        }
    }

    void ShowUpgrade(TMP_Text label, int count, bool maxed)
    {
        if (label == null) return;

        label.text = maxed ? "MAX" : $"x{count}";
        label.color = maxed ? maxColor : normalColor;
    }
}
