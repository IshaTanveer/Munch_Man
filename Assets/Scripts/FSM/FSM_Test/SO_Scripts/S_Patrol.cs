using UnityEngine;

[CreateAssetMenu(fileName = "Patrol", menuName = "FSM_NPCs/States/Patrol")]
public class Patrol : State_SO
{
    public Vector2 patrol1;
    public Vector2 patrol2;
    public override void Exit(GameObject owner, StateContext context)
    {
        
    }
    public override void UpdateState(GameObject owner, StateContext context)
    {
        Vector2 npcPos = owner.transform.position;
        if(Vector2.Distance(context.currentPatrolPoint, npcPos) < 0.1f)
        {
            SwitchPatrolPoint(context);
            owner.GetComponent<MonsterController>().FinalTarget = context.currentPatrolPoint;
        }
    }
    public override void Enter(GameObject owner, StateContext context)
    {
        context.currentPatrolPoint = patrol1;
        owner.GetComponent<MonsterController>().FinalTarget = context.currentPatrolPoint;
    }
    void SwitchPatrolPoint(StateContext context)
    {
        if(context.currentPatrolPoint == patrol1)
        {
            context.currentPatrolPoint = patrol2;
        }
        else
        {
            context.currentPatrolPoint = patrol1;
        }
    }
}
