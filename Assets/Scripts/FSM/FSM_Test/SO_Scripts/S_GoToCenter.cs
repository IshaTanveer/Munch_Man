using UnityEngine;

[CreateAssetMenu(fileName = "GoToCenter", menuName = "FSM_NPCs/States/S_GoToCenter")]
public class S_GoToCenter : State_SO
{
    public override void Exit(GameObject owner, StateContext context)
    {
        
    }
    public override void UpdateState(GameObject owner, StateContext context)
    {
        
    }
    public override void Enter(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterController>().FinalTarget = new Vector2(2.5f, 2.5f);
    }
}
