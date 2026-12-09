using UnityEngine;

[CreateAssetMenu(fileName = "Scatter", menuName = "FSM_Monster/S_Scatter")]
public class Scatter_SO : State_SO
{
    public override void Enter(GameObject owner, StateContext context)
    {
        MonsterController monsterController = owner.GetComponent<MonsterController>();
        monsterController.FinalTarget = monsterController.MonsterConf.scatterPosition;
    }
    public override void UpdateState(GameObject owner, StateContext context)
    {
        
    }
    public override void Exit(GameObject owner, StateContext context)
    {
        
    }
}
