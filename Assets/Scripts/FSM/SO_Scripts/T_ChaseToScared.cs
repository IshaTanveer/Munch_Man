using UnityEngine;

[CreateAssetMenu(fileName = "T_ChaseToScared", menuName = "MunchMan/FSM_Monster/Transitions/T_ChaseToScared")]
public class T_ChaseToScared : Transitions_SO
{
    public override bool ShouldTransition(GameObject owner, StateContext context)
    {
        if(context.levelManager.CurrentState == MonsterLevelState.Scared)
        {
            return true;
        }
        return false;
    }
}