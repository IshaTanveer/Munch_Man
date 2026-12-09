using UnityEngine;
public class DeltaController : MonsterController
{
    [SerializeField] private float chaseDistance = 6.0f; // Distance at which the monster starts chasing the player
    public override void SetChaseTarget()
    {
        base.SetChaseTarget();
        Vector2 playerPos = Player.position;
        Vector2 otherPos = MonsterConf.ChasePos; // Assuming chasePosition is defined in MonsterConf_SO
        if(Vector2.Distance(Player.position, transform.position) < chaseDistance)
        {
            FinalTarget = otherPos;
        }
        else
        {
            FinalTarget = playerPos;
        }
    }
}