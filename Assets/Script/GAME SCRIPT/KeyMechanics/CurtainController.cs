using UnityEngine;


[RequireComponent(typeof(Animator))]
public class CurtainController : MonoBehaviour
{
    [SerializeField] ShowerController shower;

    [Tooltip("Name of the Animator state that plays the closing clip (usually the clip's name).")]
    [SerializeField] string stateName = "CurtainClose";

    [SerializeField] float closeTime = 0.4f;
    [SerializeField] float openTime = 0.4f;

    Animator animator;
    int stateHash;
    float progress;

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.speed = 0f; // scrub the animation manually (reminder)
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
