using UnityEngine;

public class CollisionDetection : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && GetComponent<CollisionDetection>().enabled)
        {
            Debug.Log("eaten");
            GetComponent<MonsterController>().IsEaten = true;
        }
    }
}
