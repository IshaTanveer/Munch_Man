using UnityEngine;

[CreateAssetMenu(fileName = "T_ScatterToScared", menuName = "MunchMan/FSM_Monster/Transitions/T_ScatterToScared")]
public class T_ScatterToScared : Transitions_SO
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