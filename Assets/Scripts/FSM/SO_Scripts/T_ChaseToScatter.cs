using UnityEngine;

[CreateAssetMenu(fileName = "T_ChaseToScatter", menuName = "MunchMan/FSM_Monster/Transitions/T_ChaseToScatter")]
public class T_ChaseToScatter : Transitions_SO
{
    public override bool ShouldTransition(GameObject owner, StateContext context)
    {
        if(context.levelManager.CurrentState == MonsterLevelState.Scatter)
        {
            return true;
        }
        return false;
    }
}
