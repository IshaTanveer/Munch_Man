using System;
using Unity.VisualScripting;
using UnityEngine;

public class Game : ResetableBehaviour
{
    public event Action<int> OnScoreUpdated;
    int score = 0;
    public int Score
    {
        get => score;
        set
        {
            score = value;
            OnScoreUpdated?.Invoke(score);
        }
    }
    void OnEnable()
    {
        GameEvents.OnCookieEaten += HandleScore;
    }
    void OnDisable()
    {
        GameEvents.OnCookieEaten -= HandleScore;
    }
    void HandleScore()
    {
        Score++;
    }
    public override void Reset()
    {
        Score = 0;
    }
}
