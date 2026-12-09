using UnityEngine;

public abstract class State_SO : ScriptableObject
{
    public abstract void Enter(GameObject owner, StateContext context);
    public abstract void UpdateState(GameObject owner, StateContext context);
    public abstract void Exit(GameObject owner, StateContext context);
}
