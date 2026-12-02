using UnityEngine;

public class FirstTimechecker : MonoBehaviour
{
    public bool isFirstTime;

    public static FirstTimechecker Instance { get; private set; }

    private void Awake()
    {
        Instance = this;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    public void FinishTutorial()
    {
        isFirstTime = false;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.InTutorial = false;
        }

        Time.timeScale = 1f;
    }
}