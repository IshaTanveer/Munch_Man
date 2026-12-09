using UnityEngine;

[CreateAssetMenu(fileName = "PatrolToChase", menuName = "FSM_NPCs/Transitions/T_PatrolToChase")]
public class T_PatrolToChase : Transitions_SO
{
    public override bool ShouldTransition(GameObject owner, StateContext context)
    {
        Vector2 npcPos = owner.transform.position;
        Vector2 playerPos = owner.GetComponent<MonsterController>().Player.position;
        if(Vector2.Distance(npcPos, playerPos) < owner.GetComponent<MonsterController>().ChaseDistanceThreshold)
        {
            return true;
        }
        return false;
    }
}
