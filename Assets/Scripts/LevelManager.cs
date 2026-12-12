using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private MonsterLevelState currentState = MonsterLevelState.Scatter;
    [SerializeField] private float ScatterTime = 10.0f;
    [SerializeField] private float ChaseTime = 20.0f;
    public void ResetScatterTimer() => ScatterTime = 10.0f;
    public void ResetChaseTimer() => ChaseTime = 20.0f;
    public void DecreaseScatterTimer() => ScatterTime -= Time.deltaTime;
    public void DecreaseChaseTimer() => ChaseTime -= Time.deltaTime;
    public MonsterLevelState CurrentState => currentState;
    void Update()
    {
        StateChange();
        if(currentState == MonsterLevelState.Chase)
        {
            DecreaseChaseTimer();
        }
        if(currentState == MonsterLevelState.Scatter)
        {
            DecreaseScatterTimer();
        }
    }
    void StateChange()
    {
        if(currentState == MonsterLevelState.Scatter && ScatterTime <= 0)
        {
            currentState = MonsterLevelState.Chase;
            ResetScatterTimer();
            return;
        }
        if(currentState == MonsterLevelState.Chase && ChaseTime <= 0)
        {
            currentState = MonsterLevelState.Scatter;
            ResetChaseTimer();
            return;
        }
    }
    
}
public enum MonsterLevelState {Scatter, Chase}
