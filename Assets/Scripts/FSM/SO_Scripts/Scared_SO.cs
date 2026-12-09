using UnityEngine;

[CreateAssetMenu(fileName = "Scared", menuName = "FSM_Monster/S_Scared")]
public class Scared_SO : State_SO
{
    public override void Enter(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterAnimator>().EnterScaredState();
        owner.GetComponent<MonsterController>().IsScared = true;
        context.timer = 10.0f;
    }
    public override void UpdateState(GameObject owner, StateContext context)
    {
        context.timer -= Time.deltaTime;
        if(context.timer < 3.0f)
        {
            owner.GetComponent<MonsterAnimator>().SetScaredTimeout();
        }
    }
    public override void Exit(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterAnimator>().HandleScaredState(false);
        owner.GetComponent<MonsterController>().IsScared = false;
        context.timer = 0f;
    }
}
