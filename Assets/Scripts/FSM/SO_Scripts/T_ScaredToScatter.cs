using UnityEngine;

[CreateAssetMenu(fileName = "T_ScaredToScatter", menuName = "MunchMan/FSM_Monster/Transitions/T_ScaredToScatter")]
public class T_ScaredToScatter : Transitions_SO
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