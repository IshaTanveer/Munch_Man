using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] int lives = 3;
    public int Lives
    {
        get => lives;
        set
        {
            lives = value;
            Debug.Log("Life Lost");
        }
    }
    void OnEnable()
    {
        GameEvents.OnPlayerDead += HandlePlayerDeath;
    }
    void OnDisable()
    {
        GameEvents.OnPlayerDead -= HandlePlayerDeath;
    }
    void HandlePlayerDeath()
    {
        Lives--;
    }
}
