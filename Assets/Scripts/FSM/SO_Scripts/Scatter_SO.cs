using UnityEngine;

[CreateAssetMenu(fileName = "Scatter", menuName = "MunchMan/FSM_Monster/States/S_Scatter")]
public class Scatter_SO : State_SO
{
    public override void Enter(GameObject owner, StateContext context)
    {
        MonsterController monsterController = owner.GetComponent<MonsterController>();
        monsterController.FinalTarget = monsterController.MonsterConf.scatterPosition;
        owner.GetComponent<MonsterAnimator>().HandleDefaultState(true);
        owner.GetComponent<MonsterController>().GetNextIntermediateTarget = MonsterAINavigation.GetNextDefaultTarget;
    }
    public override void UpdateState(GameObject owner, StateContext context)
    {
        
    }
    public override void Exit(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterAnimator>().HandleDefaultState(false);   
    }
}
