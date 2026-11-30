using DG.Tweening;
using UnityEngine;

public class OptionsMenu : MonoBehaviour
{
    [Header("Responsive Positions")]
    [SerializeField] private RectTransform panel;       
    [SerializeField] private RectTransform openTarget;  
    [SerializeField] private RectTransform closedTarget; 

    [Header("Canvas Group")]
    [SerializeField] private CanvasGroup group;   

    [Header("Timing")]
    [SerializeField] private float duration = 0.4f;

    private void Awake()
    {
       
        panel.position = closedTarget.position;
        group.alpha = 0f;
        SetInteractive(false);
    }

    private void OnDestroy()
    {
        // safety net 
        panel.DOKill();
        group.DOKill();
    }

    
    public Sequence BuildOpen()
    {
        Sequence s = DOTween.Sequence();
        s.Append(panel.DOMove(openTarget.position, duration).SetEase(Ease.OutCubic));
        s.Join(group.DOFade(1f, duration));
        return s;
    }

    // exact reverse
    public Sequence BuildClose()
    {
        Sequence s = DOTween.Sequence();
        s.Append(panel.DOMove(closedTarget.position, duration).SetEase(Ease.InCubic));
        s.Join(group.DOFade(0f, duration));
        return s;
    }

    
    public void SetInteractive(bool on)
    {
        group.interactable = on;
        group.blocksRaycasts = on;
    }
}