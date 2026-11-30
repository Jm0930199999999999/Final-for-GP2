using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void OnStartClick()
    {
        SceneManager.LoadScene("In-Game");
    }

    public void OnCreditsClick()
    {
        animator.SetTrigger("Credits");
    }

    public void OnOptionsClick()
    {
        animator.SetTrigger("Options");
    }

    public void OnExitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
