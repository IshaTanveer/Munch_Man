using UnityEngine;
public class AlphaController : MonsterController
{
    public override void SetChaseTarget()
    {
        base.SetChaseTarget();
        FinalTarget = Player.position;
    }
}