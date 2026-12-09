using UnityEngine;

[CreateAssetMenu(fileName = "Chase", menuName = "FSM_NPCs/States/S_Chase")]
public class S_Chasse : State_SO
{
    public override void Exit(GameObject owner, StateContext context)
    {
        context.timer = 0.0f;
    }
    public override void UpdateState(GameObject owner, StateContext context)
    {
        MonsterController monsterController = owner.GetComponent<MonsterController>();
        Vector2 playerPos = monsterController.Player.position;
        monsterController.FinalTarget = playerPos;
        context.timer -= Time.deltaTime;
    }
    public override void Enter(GameObject owner, StateContext context)
    {
        context.timer = owner.GetComponent<MonsterController>().ChaseTimer;
    }
}
