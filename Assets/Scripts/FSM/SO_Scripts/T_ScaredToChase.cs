using UnityEngine;

[CreateAssetMenu(fileName = "T_ScaredToChase", menuName = "MunchMan/FSM_Monster/Transitions/T_ScaredToChase")]
public class T_ScaredToChase : Transitions_SO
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