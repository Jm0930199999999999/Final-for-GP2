using UnityEngine;

public enum UpgradeType { Speed, CleaningSlot, WaterStrength }

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class Upgrade : MonoBehaviour
{
    [SerializeField] float lifetime = 8f;   // despawns if the shower doesn't grab it

    [Header("Upgrade art (one sprite per type)")]
    [SerializeField] Sprite speedSprite;
    [SerializeField] Sprite cleaningSlotSprite;
    [SerializeField] Sprite waterStrengthSprite;

    public UpgradeType Type { get; private set; }

    void Awake()
    {
        Type = (UpgradeType)Random.Range(0, 3);   // 1/3 chance each

        Sprite art = Type switch
        {
            UpgradeType.Speed => speedSprite,
            UpgradeType.CleaningSlot => cleaningSlotSprite,
            _ => waterStrengthSprite
        };

        if (art != null) GetComponent<SpriteRenderer>().sprite = art;

        Destroy(gameObject, lifetime);
    }
}
