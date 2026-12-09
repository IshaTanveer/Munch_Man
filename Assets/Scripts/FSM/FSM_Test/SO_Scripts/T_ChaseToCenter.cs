using UnityEngine;

[CreateAssetMenu(fileName = "ChaseToCenter", menuName = "FSM_NPCs/Transitions/T_ChaseToCenter")]
public class T_ChaseToCenter : Transitions_SO
{
    public override bool ShouldTransition(GameObject owner, StateContext context)
    {
        if(context.timer <= 0f)
        {
            return true;
        }
        return false;
    }
}
