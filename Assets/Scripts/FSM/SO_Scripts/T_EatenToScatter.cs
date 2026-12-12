using UnityEngine;

[CreateAssetMenu(fileName = "T_EatenToScatter", menuName = "MunchMan/FSM_Monster/Transitions/T_EatenToScatter")]
public class T_EatenToScatter : Transitions_SO
{
    public override bool ShouldTransition(GameObject owner, StateContext context)
    {
        bool isEaten = owner.GetComponent<MonsterController>().IsEaten;
        MonsterLevelState currentState = context.levelManager.CurrentState;
        if(!isEaten && currentState == MonsterLevelState.Scatter)
        {
            return true;
        }
        return false;
    }
}