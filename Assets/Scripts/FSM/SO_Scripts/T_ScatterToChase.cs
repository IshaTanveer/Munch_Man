using UnityEngine;

[CreateAssetMenu(fileName = "T_ScatterToChase", menuName = "MunchMan/FSM_Monster/Transitions/T_ScatterToChase")]
public class T_ScatterToChase : Transitions_SO
{
    public override bool ShouldTransition(GameObject owner, StateContext context)
    {
        if(context.levelManager.CurrentState == MonsterLevelState.Chase)
        {
            return true;
        }
        return false;
    }
}
