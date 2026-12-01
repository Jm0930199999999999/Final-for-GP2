using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneController : MonoBehaviour
{
    [Header("Animators")]
    [SerializeField] private Animator animator;

    [Header("Buttons")]
    [SerializeField] private Animator[] buttonAnimators;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        // Reacquire button Animator references.
        foreach (Animator buttonAnimator in buttonAnimators)
        {
            if (buttonAnimator != null)
                buttonAnimator.Rebind();
        }

        // Reset the main Animator.
        if (animator != null)
            animator.Rebind();
    }

    public void OnButtonClick()
    {
        SoundEffectManager.Play("ButtonClick");
    }

    public void OnStartClick()
    {
        SceneManager.LoadScene("In-Game");
    }

    public void OnMainMenuClick()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void OnCreditsClick()
    {
        if (animator != null)
            animator.SetTrigger("Credits");
    }

    public void OnOptionsClick()
    {
        if (animator != null)
            animator.SetTrigger("Options");
    }

    public void OnExitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
