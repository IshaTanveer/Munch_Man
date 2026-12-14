using UnityEngine;

public class EatPlayer : MonoBehaviour
{
    LevelManager levelManager;
    void Start()
    {
        levelManager = GameObject.FindWithTag("LevelManager").GetComponent<LevelManager>();
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if(ShouldEatPlayer(other) && GetComponent<EatPlayer>().enabled)
        {
            GameEvents.PlayerDead();
        }
    }
    bool ShouldEatPlayer(Collider2D other)
    {
        if(!other.CompareTag("Monster")) return false;
        bool isEaten = other.gameObject.GetComponent<MonsterController>().IsEaten;
        bool isScared = levelManager.CurrentState == MonsterLevelState.Scared;
        return !isEaten && !isScared;
    }
}
