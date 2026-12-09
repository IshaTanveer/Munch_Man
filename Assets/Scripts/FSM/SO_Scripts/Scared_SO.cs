using UnityEngine;

[CreateAssetMenu(fileName = "Scared", menuName = "FSM_Monster/S_Scared")]
public class Scared_SO : State_SO
{
    public override void Enter(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterController>().IsScared = true;
    }
    public override void UpdateState(GameObject owner, StateContext context)
    {
        
    }
    public override void Exit(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterController>().IsScared = false;
    }
}
