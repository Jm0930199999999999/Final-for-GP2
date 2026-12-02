using UnityEngine;
using DG.Tweening;

public class Tutorial : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Panels")]
    [SerializeField] private CanvasGroup[] panels = new CanvasGroup[5];

    [Header("Settings")]
    [SerializeField] private int startingPanel = 0;
    [SerializeField] private float fadeDuration = 0.3f;

    private int currentPanel;
    private bool isSwitching;

    private Sequence transitionSequence;

    private void Start()
    {
        // Don't start the slideshow if tutorial is disabled
        if (!gameManager.InTutorial)
        {
            gameObject.SetActive(false);
            return;
        }

        currentPanel = Mathf.Clamp(
            startingPanel, 0, panels.Length - 1
        );

        for (int i = 0; i < panels.Length; i++)
        {
            bool isCurrent = i == currentPanel;

            panels[i].gameObject.SetActive(isCurrent);
            panels[i].alpha = isCurrent ? 1f : 0f;
            panels[i].interactable = isCurrent;
            panels[i].blocksRaycasts = isCurrent;
        }
    }

    public void NextPanel()
    {
        if (!gameManager.InTutorial)
            return;

        int nextIndex = (currentPanel + 1) % panels.Length;
        SwitchPanel(nextIndex);
    }

    public void PreviousPanel()
    {
        if (!gameManager.InTutorial)
            return;

        int previousIndex =
            (currentPanel - 1 + panels.Length) % panels.Length;

        SwitchPanel(previousIndex);
    }

    private void SwitchPanel(int targetIndex)
    {
        if (isSwitching)
            return;

        isSwitching = true;

        CanvasGroup from = panels[currentPanel];
        CanvasGroup to = panels[targetIndex];

        from.interactable = false;
        from.blocksRaycasts = false;

        to.gameObject.SetActive(true);
        to.alpha = 0f;
        to.interactable = false;
        to.blocksRaycasts = false;

        transitionSequence = DOTween.Sequence().SetUpdate(true);

        transitionSequence.Append(
            from.DOFade(0f, fadeDuration)
        );

        transitionSequence.AppendCallback(() =>
        {
            from.gameObject.SetActive(false);
        });

        transitionSequence.Append(
            to.DOFade(1f, fadeDuration)
        );

        transitionSequence.AppendCallback(() =>
        {
            to.interactable = true;
            to.blocksRaycasts = true;

            currentPanel = targetIndex;
            isSwitching = false;
        });
    }

    private void OnDestroy()
    {
        transitionSequence?.Kill();
    }
}