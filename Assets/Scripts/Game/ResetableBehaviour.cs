using UnityEngine;

public abstract class ResetableBehaviour : MonoBehaviour
{
    ResetManager resetManager;
    void Awake()
    {
        resetManager = GameObject.FindWithTag("LevelManager").GetComponent<ResetManager>();
        RegisterObjects();
    }
    public abstract void Reset();
    public virtual void LateReset(){}
    void RegisterObjects()
    {
        resetManager.RegisterObjects(this);
    }
}
