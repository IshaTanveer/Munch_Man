using UnityEngine;

[CreateAssetMenu(fileName = "Chase", menuName = "FSM_Monster/S_Chase")]
public class Chase_SO : State_SO
{
    public override void Enter(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterAnimator>().HandleDefaultState(true);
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
