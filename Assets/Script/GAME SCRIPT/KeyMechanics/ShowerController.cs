using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class ShowerController : MonoBehaviour
{
    const int MaxSlots = 5;

    [Header("Movement (WASD)")]
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float maxMoveSpeed = 12f;
    [SerializeField] float speedBoost = 1.25f;
    [SerializeField] Vector2 minBounds = new(-8f, -4f);
    [SerializeField] Vector2 maxBounds = new(8f, 4f);

    [Header("Cleaning")]
    [SerializeField] Transform[] slots;
    [SerializeField] int capacity = 1;
    [SerializeField] float waterStrength = 1f;
    [SerializeField] float maxWaterStrength = 3f;
    [SerializeField] float strengthBoost = 0.5f;
    [SerializeField] ParticleSystem sprayFx;

    [Header("Player Animation")]
    [SerializeField] Animator playerAnimator;

    readonly List<Incel> caught = new();

    public int Capacity => capacity;
    public float WaterStrength => waterStrength;

    // HUD
    public int MaxCapacity => slots == null ? 0 : Mathf.Min(MaxSlots, slots.Length);
    public int SpeedUpgrades { get; private set; }
    public int StrengthUpgrades { get; private set; }

    public float GetSlotProgress(int index)
    {
        return index < caught.Count ? caught[index].CleanProgress : 0f;
    }

    public bool HasIncelInside => caught.Count > 0;
    public int SlotUpgrades => capacity - 1;

    public bool IsSpeedMaxed => moveSpeed >= maxMoveSpeed - 0.001f;
    public bool IsSlotsMaxed => capacity >= MaxCapacity;
    public bool IsStrengthMaxed => waterStrength >= maxWaterStrength - 0.001f;

    void Awake()
    {
        var rb = GetComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            return;

        Move();
        CleanCaught();
    }

    void Move()
    {
        var kb = Keyboard.current;

        if (kb == null)
            return;

        Vector2 input = new(
            (kb.dKey.isPressed ? 1f : 0f) -
            (kb.aKey.isPressed ? 1f : 0f),

            (kb.wKey.isPressed ? 1f : 0f) -
            (kb.sKey.isPressed ? 1f : 0f)
        );

        if (input.sqrMagnitude > 1f)
            input.Normalize();

        Vector2 pos = (Vector2)transform.position +
                       input * moveSpeed * Time.deltaTime;

        pos.x = Mathf.Clamp(pos.x, minBounds.x, maxBounds.x);
        pos.y = Mathf.Clamp(pos.y, minBounds.y, maxBounds.y);

        transform.position = pos;
    }

    void CleanCaught()
    {
        bool isShowering = caught.Count > 0;

        // Update Player Animator
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("Showering", isShowering);
        }

        // Clean all caught incels
        for (int i = caught.Count - 1; i >= 0; i--)
        {
            caught[i].Clean(Time.deltaTime * waterStrength);
        }

        // Play or stop shower particle effect
        if (sprayFx != null)
        {
            if (isShowering && !sprayFx.isPlaying)
            {
                sprayFx.Play();
            }
            else if (!isShowering && sprayFx.isPlaying)
            {
                sprayFx.Stop();
            }
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            return;

        // Pick up upgrades
        if (other.TryGetComponent(out Upgrade u))
        {
            ApplyUpgrade(u.Type);
            Destroy(u.gameObject);
            SoundEffectManager.Play("PickUp");
            return;
        }

        if (caught.Count >= capacity)
            return;

        if (slots == null || caught.Count >= slots.Length)
            return;

        // Catch incels
        if (!other.TryGetComponent(out Incel incel) ||
            incel.State != Incel.IncelState.Wandering)
            return;

        incel.Catch(slots[caught.Count]);
        caught.Add(incel);

        SoundEffectManager.Play("Showering");

        incel.OnCleansed += HandleIncelCleansed;
    }

    void ApplyUpgrade(UpgradeType type)
    {
        switch (type)
        {
            case UpgradeType.Speed:
                moveSpeed = Mathf.Min(
                    moveSpeed * speedBoost,
                    maxMoveSpeed
                );

                SpeedUpgrades++;
                break;

            case UpgradeType.CleaningSlot:
                capacity = Mathf.Min(
                    capacity + 1,
                    Mathf.Min(MaxSlots, slots.Length)
                );
                break;

            case UpgradeType.WaterStrength:
                waterStrength = Mathf.Min(
                    waterStrength + strengthBoost,
                    maxWaterStrength
                );

                StrengthUpgrades++;
                break;
        }
    }

    void HandleIncelCleansed(Incel incel)
    {
        incel.OnCleansed -= HandleIncelCleansed;

        caught.Remove(incel);

        SoundEffectManager.Play("Cleaned");

        // Re-seat remaining incels in order
        for (int i = 0; i < caught.Count; i++)
        {
            caught[i].transform.SetParent(slots[i], false);
        }

        // Update Animator immediately when an incel is cleansed
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("Showering", caught.Count > 0);
        }

        // Stop shower effect if all slots are empty
        if (caught.Count == 0 && sprayFx != null)
        {
            sprayFx.Stop();
        }
    }
}