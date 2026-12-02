using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    [Header("Responsive Positions")]
    [SerializeField] private RectTransform panel;
    [SerializeField] private RectTransform openTarget;
    [SerializeField] private RectTransform closedTarget;

    [Header("Canvas Groups")]
    [SerializeField] private CanvasGroup overlay;
    [SerializeField] private CanvasGroup menuGroup;
    [SerializeField] private CanvasGroup[] buttonGroups;

    [Header("Options Panel")]
    [SerializeField] private OptionsMenu optionsMenu;

    [Header("Animated Controls")]
    [SerializeField] private Transform[] buttonTransforms;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Text statusText;

    [Header("Timing")]
    [SerializeField] private float duration = 0.4f;
    [SerializeField] private float stagger = 0.08f;

    private Sequence currentTween;
    private bool isOpen;
    private bool optionsOpen;

    private GameManager gameManager;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        panel.position = closedTarget.position;

        overlay.alpha = 0f;
        overlay.blocksRaycasts = false;

        menuGroup.alpha = 0f;
        menuGroup.interactable = false;
        menuGroup.blocksRaycasts = false;

        PrepareButtons();

        SetStatus("Gameplay running. Press Escape.");
    }

    private void OnDestroy()
    {
        currentTween?.Kill();
    }

    private void Update()
    {
        if (!CanPause()) return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (optionsOpen)
                CloseOptions();
            else if (isOpen)
                ClosePauseMenu();
            else
                OpenPauseMenu();
        }
    }

    public void OnButtonClick()
    {
        SoundEffectManager.Play("ButtonClick");
    }

    private bool CanPause()
    {
        return GameManager.Instance == null ||
               GameManager.Instance.IsPlaying;
    }

    public void OpenPauseMenu()
    {
        if (isOpen || !CanPause()) return;

        isOpen = true;

        currentTween?.Kill();

        PrepareButtons();

        panel.position = closedTarget.position;

        overlay.alpha = 0f;
        menuGroup.alpha = 0f;
        menuGroup.interactable = false;
        menuGroup.blocksRaycasts = true;
        overlay.blocksRaycasts = true;

        if (pauseButton != null)
            pauseButton.interactable = false;

        Time.timeScale = 0f;

        SetStatus("Gameplay paused.");

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Append(overlay.DOFade(0.72f, 0.25f));
        currentTween.Join(
            panel.DOMove(openTarget.position, duration)
                .SetEase(Ease.OutCubic));

        currentTween.Join(menuGroup.DOFade(1f, duration));

        currentTween.Insert(0.18f, CreateButtonIntro());

        currentTween.OnComplete(() =>
        {
            menuGroup.interactable = true;
        });

        currentTween.OnKill(() => currentTween = null);
    }

    public void ClosePauseMenu()
    {
        if (!isOpen) return;

        isOpen = false;

        currentTween?.Kill();

        menuGroup.interactable = false;

        SetStatus("Closing pause menu...");

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Append(
            panel.DOMove(closedTarget.position, duration)
                .SetEase(Ease.InCubic));

        currentTween.Join(menuGroup.DOFade(0f, duration));
        currentTween.Join(overlay.DOFade(0f, duration));

        if (optionsOpen && optionsMenu != null)
        {
            optionsOpen = false;
            optionsMenu.SetInteractive(false);
            currentTween.Join(optionsMenu.BuildClose());
        }

        currentTween.OnComplete(() =>
        {
            menuGroup.blocksRaycasts = false;
            overlay.blocksRaycasts = false;

            if (pauseButton != null)
                pauseButton.interactable = true;

            // Check whether the tutorial is still active.
            if (gameManager != null && gameManager.InTutorial==true)
            {
                Time.timeScale = 0f;
                SetStatus("Tutorial still active. Game remains paused.");
            }
            else
            {
                Time.timeScale = 1f;
                SetStatus("Gameplay resumed.");
            }

            Debug.Log("InTutorial: " +
                (gameManager != null && gameManager.InTutorial));

            Debug.Log("Time.timeScale: " + Time.timeScale);
        });

        currentTween.OnKill(() => currentTween = null);
    }

    public void OpenOptions()
    {
        if (!isOpen || optionsOpen || optionsMenu == null) return;

        optionsOpen = true;

        currentTween?.Kill();

        menuGroup.interactable = false;
        menuGroup.blocksRaycasts = false;

        SetStatus("Options opened.");

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Append(menuGroup.DOFade(0f, duration));
        currentTween.Join(optionsMenu.BuildOpen());

        currentTween.OnComplete(() =>
        {
            optionsMenu.SetInteractive(true);
        });

        currentTween.OnKill(() => currentTween = null);
    }

    public void CloseOptions()
    {
        if (!optionsOpen || optionsMenu == null) return;

        optionsOpen = false;

        currentTween?.Kill();

        optionsMenu.SetInteractive(false);
        menuGroup.blocksRaycasts = true;

        SetStatus("Back to the pause menu.");

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Append(optionsMenu.BuildClose());
        currentTween.Join(menuGroup.DOFade(1f, duration));

        currentTween.OnComplete(() =>
        {
            menuGroup.interactable = true;
        });

        currentTween.OnKill(() => currentTween = null);
    }

    public void ShowMainMenuMessage()
    {
        SetStatus("MAIN MENU selected.");
    }

    private Sequence CreateButtonIntro()
    {
        Sequence buttons = DOTween.Sequence();

        for (int i = 0; i < buttonTransforms.Length; i++)
        {
            float time = i * stagger;

            buttons.Insert(
                time,
                buttonTransforms[i].DOScale(1f, 0.2f)
                    .SetEase(Ease.OutBack));

            buttons.Insert(
                time,
                buttonGroups[i].DOFade(1f, 0.2f));
        }

        return buttons;
    }

    private void PrepareButtons()
    {
        for (int i = 0; i < buttonTransforms.Length; i++)
        {
            buttonTransforms[i].localScale = Vector3.one * 0.85f;
            buttonGroups[i].alpha = 0f;
        }
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
