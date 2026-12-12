using UnityEngine;

[CreateAssetMenu(fileName = "Chase", menuName = "MunchMan/FSM_Monster/States/S_Chase")]
public class Chase_SO : State_SO
{
    public override void Enter(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterAnimator>().HandleDefaultState(true);
        owner.GetComponent<MonsterController>().GetNextIntermediateTarget = MonsterAINavigation.GetNextDefaultTarget;
    }
    public override void UpdateState(GameObject owner, StateContext context)
    {
        MonsterController monsterController = owner.GetComponent<MonsterController>();
        monsterController.SetChaseTarget();
    }
    public override void Exit(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterAnimator>().HandleDefaultState(false);
    }
}
