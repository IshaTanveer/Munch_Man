using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Eaten", menuName = "MunchMan/FSM_Monster/States/S_Eaten")]
public class Eaten_SO : State_SO
{
    public override void Enter(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterAnimator>().HandleEatenState(true);
        MonsterController monsterController = owner.GetComponent<MonsterController>();
        List<Vector3> configuredPositions = monsterController.MonsterConf.ChamberPts;
        if(configuredPositions.Count > 0)
        {
            context.ChamberPts = configuredPositions;
            context.numOfChamberPts = context.ChamberPts.Count;
            context.currentPosIndex = 0;
            context.currentPos = context.ChamberPts[context.currentPosIndex];
        }
        monsterController.FinalTarget = context.currentPos;
        monsterController.GetNextIntermediateTarget = MonsterAINavigation.GetNextEatenTarget;
    }
    public override void UpdateState(GameObject owner, StateContext context)
    {
        Vector3 currentPosition = owner.transform.position;
        MonsterController monster = owner.GetComponent<MonsterController>();
        if(Vector2.Distance(currentPosition, context.currentPos) > 0.1f) return;
        if(context.currentPosIndex >= context.numOfChamberPts - 1)
        {
            monster.IsEaten = false;
            return;
        }
        context.currentPosIndex++;
        context.currentPos = context.ChamberPts[context.currentPosIndex];
        monster.FinalTarget = context.currentPos;
        
    }
    public override void Exit(GameObject owner, StateContext context)
    {
        owner.GetComponent<MonsterAnimator>().HandleEatenState(false);
        MonsterController monsterController = owner.GetComponent<MonsterController>();
        monsterController.GetNextIntermediateTarget = MonsterAINavigation.GetNextDefaultTarget;
        
    }
    bool HasReachedFinalPos(StateContext context)
    {
        return context.currentPosIndex == context.numOfChamberPts - 1;
    }
}
