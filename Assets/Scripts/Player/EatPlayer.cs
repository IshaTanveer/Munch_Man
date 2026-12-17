using UnityEngine;

public class EatPlayer : ResetableBehaviour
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
            Player player = GetComponentInParent<Player>();
            player.HandlePlayerDeath();
            GameEvents.PlayerDead(player.Lives);
        }
    }
    bool ShouldEatPlayer(Collider2D other)
    {
        if(!other.CompareTag("Monster")) return false;
        bool isEaten = other.gameObject.GetComponent<MonsterController>().IsEaten;
        bool isScared = levelManager.CurrentState == MonsterLevelState.Scared;
        return !isEaten && !isScared;
    }

    public override void Reset()
    {
        
    }
}
