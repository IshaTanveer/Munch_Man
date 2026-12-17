using System;
using UnityEngine;

public class Player : ResetableBehaviour
{
    [SerializeField] int lives = 3;
    
    public event Action<int> OnLivesUpdated;
    public int Lives
    {
        get => lives;
        set
        {
            lives = value;
            OnLivesUpdated?.Invoke(lives);
            if(lives == 0) {
                GameEvents.GameOver();
            }
        }
    }

    public override void Reset()
    {
        Lives = 3;
    }
    public void HandlePlayerDeath()
    {
        Lives--;
    }
}
