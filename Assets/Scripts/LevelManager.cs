using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public bool isScared; //temporary variable to check if the monster is scared or not
    [SerializeField] private MonsterLevelState currentState = MonsterLevelState.Scatter;
    [SerializeField] private MonsterLevelState lastState = MonsterLevelState.Scatter;
    [SerializeField] private float ScatterTime = 10.0f;
    [SerializeField] private float ChaseTime = 20.0f;
    [SerializeField] private float scaredTime = 10.0f;
    public float ScaredTime => scaredTime;
    public void ResetScatterTimer() => ScatterTime = 10.0f;
    public void ResetChaseTimer() => ChaseTime = 20.0f;
    public void ResetScaredTimer() => scaredTime = 10.0f;
    public void DecreaseScatterTimer() => ScatterTime -= Time.deltaTime;
    public void DecreaseChaseTimer() => ChaseTime -= Time.deltaTime;
    public void DecreaseScaredTimer() => scaredTime -= Time.deltaTime;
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
        if(currentState == MonsterLevelState.Scared)
        {
            DecreaseScaredTimer();
        }
    }
    void StateChange()
    {
        if(currentState == MonsterLevelState.Scatter && ScatterTime <= 0)
        {
            currentState = MonsterLevelState.Chase;
            lastState = MonsterLevelState.Chase;
            ResetScatterTimer();
            return;
        }
        if(currentState == MonsterLevelState.Chase && ChaseTime <= 0)
        {
            currentState = MonsterLevelState.Scatter;
            lastState = MonsterLevelState.Scatter;
            ResetChaseTimer();
            return;
        }
        if (isScared)
        {
            currentState = MonsterLevelState.Scared;
        }
        if(currentState == MonsterLevelState.Scared && ScaredTime <= 0)
        {
            ResetScaredTimer();
            currentState = lastState;
            isScared = false;
        }
    }
    
}
public enum MonsterLevelState {Scatter, Chase, Scared}
