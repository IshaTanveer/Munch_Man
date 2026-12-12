using UnityEngine;
public class CharlieController : MonsterController
{
    public override void SetChaseTarget()
    {
        Vector3 playerPos = Player.position;
        Vector2 playerDir = Player.GetComponent<PlayerMovement>().PlayerDirection;
        Vector3 offset = new Vector3(-playerDir.x, -playerDir.y, 0) * 4.0f; 
        FinalTarget = playerPos + offset;
    }
}