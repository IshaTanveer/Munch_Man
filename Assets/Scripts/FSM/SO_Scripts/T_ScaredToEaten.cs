using UnityEngine;

[CreateAssetMenu(fileName = "T_ScaredToEaten", menuName = "MunchMan/FSM_Monster/Transitions/T_ScaredToEaten")]
public class T_ScaredToEaten : Transitions_SO
{
    public override bool ShouldTransition(GameObject owner, StateContext context)
    {
        if(owner.GetComponent<MonsterController>().IsEaten)
        {
            return true;
        }
        return false;
    }
}