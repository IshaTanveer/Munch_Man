using UnityEngine;

[CreateAssetMenu(fileName = "CenterToPatrol", menuName = "FSM_NPCs/Transitions/T_CenterToPatrol")]
public class T_CenterToPatrol : Transitions_SO
{
    public override bool ShouldTransition(GameObject owner, StateContext context)
    {
        Vector2 npcPos = owner.transform.position;
        Vector2 centerPos = owner.GetComponent<MonsterController>().FinalTarget;
        if(Vector2.Distance(npcPos, centerPos) < 0.1f)
        {
            return true;
        }
        return false;
    }
}
