using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState { Playing, Won, Lost }

    public static GameManager Instance { get; private set; }

    [SerializeField] float timeLimit = 600f;
    [SerializeField] int quota = 20;

    public GameState State { get; private set; } = GameState.Playing;
    public bool IsPlaying => State == GameState.Playing;
    public float TimeRemaining { get; private set; }
    public int CleansedCount { get; private set; }
    public int Quota => quota;
    public int Score { get; private set; }

    [Header("DOTWEEN")]
    [SerializeField] private CanvasGroup winGroup;
    [SerializeField] private CanvasGroup loseGroup;
    [SerializeField] private float duration = 0.4f;

    private Tween currentTween;

    public event Action<GameState> GameEnded;

    private FirstTimechecker firstTimeChecker;

    public bool InTutorial = false;

    void Awake()
    {
        Instance = this;

        firstTimeChecker = FindFirstObjectByType<FirstTimechecker>();

        InTutorial = firstTimeChecker != null && firstTimeChecker.isFirstTime;

        Time.timeScale = InTutorial ? 0f : 1f;

        TimeRemaining = timeLimit;

        HideGroup(winGroup);
        HideGroup(loseGroup);
    }

    void OnDestroy()
    {

        currentTween?.Kill();
    }

    void Update()
    {
        if (!IsPlaying) return;

        TimeRemaining -= Time.deltaTime;
        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            End(GameState.Lost); 
        }
    }

    public void RegisterCleansed(int points)
    {
        if (!IsPlaying) return;

        CleansedCount++;
        Score += points;
        if (CleansedCount >= quota) End(GameState.Won);
    }

    void End(GameState result)
    {
        State = result;
        GameEnded?.Invoke(result);
        ShowEndPanel(result == GameState.Won ? winGroup : loseGroup);
    }


    public void RestartLevel()
    {

        DOTween.KillAll();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    public void ExitTutorial()
    {
        if (firstTimeChecker != null)
            firstTimeChecker.FinishTutorial();

        InTutorial = false;

        Time.timeScale = 1f;

        Debug.Log("Tutorial finished.");
    }



    public void QuitGame()
    {
        SceneManager.LoadScene("StartMenu");

    }


    private void HideGroup(CanvasGroup group)
    {
        if (group == null) return;
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;
        group.gameObject.SetActive(false);
    }

    private void ShowEndPanel(CanvasGroup group)
    {
        currentTween?.Kill();

        Time.timeScale = 0f;
        if (group == null) return;


        group.gameObject.SetActive(true);
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = true;


        currentTween = group.DOFade(1f, duration)
            .SetUpdate(true)
            .OnComplete(() => group.interactable = true)
            .OnKill(() => currentTween = null);
    }
}