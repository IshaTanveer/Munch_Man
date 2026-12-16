using UnityEngine;

public abstract class ResetableBehaviour : MonoBehaviour
{
    ResetManager resetManager;
    void Awake()
    {
        resetManager = GameObject.FindWithTag("LevelManager").GetComponent<ResetManager>();
    }
    public abstract void reset();
    void RegisterObjects()
    {
        resetManager.RegisterObjects(this);
    }
}
