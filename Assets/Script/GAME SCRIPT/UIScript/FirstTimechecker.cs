using UnityEngine;

public class FirstTimechecker : MonoBehaviour
{
    public bool isFirstTime;

    public static FirstTimechecker Instance { get; private set; }

    private void Awake()
    {
        // Check if another instance already exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Register this as the main instance
        Instance = this;

        // Keep this object when changing scenes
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

    private void OnDestroy()
    {
        // Clear the reference if this is the current instance
        if (Instance == this)
        {
            Instance = null;
        }
    }
}