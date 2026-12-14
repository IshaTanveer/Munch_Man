using UnityEngine;

public class Portal : MonoBehaviour
{
    public Vector2Int EntryDirOther {get; set;}
    public void OnTriggerEnter2D(Collider2D other)
    {
        IPortable portable = other.GetComponentInParent<IPortable>();
        if (portable != null)
            portable.Teleport(transform.position, EntryDirOther);
    }
}
