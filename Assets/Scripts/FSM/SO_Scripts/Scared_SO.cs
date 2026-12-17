using UnityEngine;

[CreateAssetMenu(fileName = "Scared", menuName = "MunchMan/FSM_Monster/States/S_Scared")]
public class Scared_SO : State_SO
{
    public override void Enter(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterAnimator>().EnterScaredState();
        owner.GetComponent<MonsterController>().GetNextIntermediateTarget = MonsterAINavigation.GetNextRandomTarget;
        owner.GetComponent<CollisionDetection>().enabled = true;
    }
    public override void UpdateState(GameObject owner, StateContext context)
    {
        context.timer -= Time.deltaTime;

        float time = context.levelManager.ScaredTime;
        MonsterAnimator animator = owner.GetComponent<MonsterAnimator>();

        if(time < 3.0f && !context.ScaredTimeout)
        {
            animator.SetScaredTimeout();
            context.ScaredTimeout = true;
        }
        else if (time >= 3.0f && context.ScaredTimeout)                       
        {
            animator.ClearScaredTimeout();                                     
            context.ScaredTimeout = false;                                 
        }
    }
    public override void Exit(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterAnimator>().ExitScaredState();
        context.ScaredTimeout = false;
        owner.GetComponent<CollisionDetection>().enabled = false;
    }
}
