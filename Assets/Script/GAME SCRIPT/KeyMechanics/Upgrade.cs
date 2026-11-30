using UnityEngine;

public enum UpgradeType { Speed, CleaningSlot, WaterStrength }

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class Upgrade : MonoBehaviour
{
    [SerializeField] float lifetime = 8f;   // despawns if the shower doesn't grab it

    [Header("Animator state names (must match the state names in the controller)")]
    [SerializeField] string speedState = "Speed";
    [SerializeField] string cleaningSlotState = "CleaningSlot";
    [SerializeField] string waterStrengthState = "WaterStrength";

    [Header("Static art, only used if the prefab has no Animator")]
    [SerializeField] Sprite speedSprite;
    [SerializeField] Sprite cleaningSlotSprite;
    [SerializeField] Sprite waterStrengthSprite;

    public UpgradeType Type { get; private set; }

    void Awake()
    {
        Type = (UpgradeType)Random.Range(0, 3);   // 1/3 chance each

        if (TryGetComponent(out Animator animator))
        {
            // Jump straight to this type's animation (no transitions or parameters needed)
            string state = Type switch
            {
                UpgradeType.Speed => speedState,
                UpgradeType.CleaningSlot => cleaningSlotState,
                _ => waterStrengthState
            };
            animator.Play(state);
        }
        else
        {
            Sprite art = Type switch
            {
                UpgradeType.Speed => speedSprite,
                UpgradeType.CleaningSlot => cleaningSlotSprite,
                _ => waterStrengthSprite
            };
            if (art != null) GetComponent<SpriteRenderer>().sprite = art;
        }

        Destroy(gameObject, lifetime);
    }
}
