using UnityEngine;

[CreateAssetMenu(fileName = "T_EatenToChase", menuName = "MunchMan/FSM_Monster/Transitions/T_EatenToChase")]
public class T_EatenToChase : Transitions_SO
{
    public override bool ShouldTransition(GameObject owner, StateContext context)
    {
        bool isEaten = owner.GetComponent<MonsterController>().IsEaten;
        MonsterLevelState currentState = context.levelManager.CurrentState;
        if(!isEaten && currentState == MonsterLevelState.Chase)
        {
            return true;
        }
        return false;
    }
}