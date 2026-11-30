using System;
using UnityEngine;
using DG.Tweening;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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

    private Sequence currentTween;


    public event Action<GameState> GameEnded;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        TimeRemaining = timeLimit;
        winGroup.alpha = 0f;
        loseGroup.alpha = 0f;
    }

    void Update()
    {
        if (!IsPlaying) return;

        TimeRemaining -= Time.deltaTime;
        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            End(GameState.Lost);       // time ran out before the quota was met, Lose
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
        if (result == GameState.Won)
        {
            Win();
        }
        else
        {
            Lose();
        }
    }

    private void Win()
    {
        // Stop any unfinished closing animation before starting the opening animation.        // DOTween: Immediately stops the currently stored sequence, if one exists.
        currentTween?.Kill();
        // Reset all animated objects so the entrance always starts consistently.
        winGroup.alpha = 0f;
        winGroup.interactable = false;
        winGroup.blocksRaycasts = true;
        Time.timeScale = 0f;
        // DOTween: Creates the master opening sequence and allows it to run while timeScale is 0.
        currentTween = DOTween.Sequence().SetUpdate(true);
        // DOTween: Moves the panel to OpenTarget at the same time, slowing smoothly near the end.
        // DOTween: Fades in the menu content alongside the panel movement.
        currentTween.Join(winGroup.DOFade(1f, duration));
        // DOTween: Inserts the nested staggered button sequence 0.18 seconds after opening begins.
        // DOTween: Enables button interaction only after the complete opening sequence finishes.
        currentTween.OnComplete(() => winGroup.interactable = true);
        // DOTween: Clears the stored reference whenever this sequence is killed.
        currentTween.OnKill(() => currentTween = null);
    }

    private void Lose()
    {
        // Stop any unfinished closing animation before starting the opening animation.        // DOTween: Immediately stops the currently stored sequence, if one exists.
        currentTween?.Kill();
        // Reset all animated objects so the entrance always starts consistently.
        loseGroup.alpha = 0f;
        loseGroup.interactable = false;
        loseGroup.blocksRaycasts = true;
        Time.timeScale = 0f;
        // DOTween: Creates the master opening sequence and allows it to run while timeScale is 0.
        currentTween = DOTween.Sequence().SetUpdate(true);
        // DOTween: Moves the panel to OpenTarget at the same time, slowing smoothly near the end.
        // DOTween: Fades in the menu content alongside the panel movement.
        currentTween.Join(loseGroup.DOFade(1f, duration));
        // DOTween: Inserts the nested staggered button sequence 0.18 seconds after opening begins.
        // DOTween: Enables button interaction only after the complete opening sequence finishes.
        currentTween.OnComplete(() => winGroup.interactable = true);
        // DOTween: Clears the stored reference whenever this sequence is killed.
        currentTween.OnKill(() => currentTween = null);
    }
}
