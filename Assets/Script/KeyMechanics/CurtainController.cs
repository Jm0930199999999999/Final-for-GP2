using UnityEngine;

// Put this on the curtain object (the one with the Animator that holds the curtain-closing clip).
// The curtain closes while any incel is in a slot, and opens again when the shower is empty.
[RequireComponent(typeof(Animator))]
public class CurtainController : MonoBehaviour
{
    [SerializeField] ShowerController shower;

    [Tooltip("Name of the Animator state that plays the closing clip (usually the clip's name).")]
    [SerializeField] string stateName = "CurtainClose";

    [SerializeField] float closeTime = 0.4f;   // seconds to fully close
    [SerializeField] float openTime = 0.4f;    // seconds to fully open

    Animator animator;
    int stateHash;
    float progress;   // 0 = open (first frame of the clip), 1 = closed (last frame)

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.speed = 0f;                          // we scrub the clip ourselves
        stateHash = Animator.StringToHash(stateName);
        Apply();
    }

    void Update()
    {
        if (shower == null) return;

        float target = shower.HasIncelInside ? 1f : 0f;
        if (Mathf.Approximately(progress, target)) return;

        float duration = target > progress ? closeTime : openTime;
        progress = Mathf.MoveTowards(progress, target, Time.deltaTime / Mathf.Max(0.01f, duration));
        Apply();
    }

    void Apply() => animator.Play(stateHash, 0, progress);
}
