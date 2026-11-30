using UnityEngine;

public enum UpgradeType { Speed, CleaningSlot, WaterStrength }

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class Upgrade : MonoBehaviour
{
    [SerializeField] float lifetime = 8f;  

    [Header("Animator state names")]
    [SerializeField] string speedState = "Speed";
    [SerializeField] string cleaningSlotState = "CleaningSlot";
    [SerializeField] string waterStrengthState = "WaterStrength";

    [Header("Static art")]
    [SerializeField] Sprite speedSprite;
    [SerializeField] Sprite cleaningSlotSprite;
    [SerializeField] Sprite waterStrengthSprite;

    public UpgradeType Type { get; private set; }

    void Awake()
    {
        Type = (UpgradeType)Random.Range(0, 3);   // 1/3 chance 

        if (TryGetComponent(out Animator animator))
        {
            // Jump straight to the specific incel's animation (wala ng transition parameters cus fuck my life)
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
