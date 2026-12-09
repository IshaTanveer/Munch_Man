using UnityEngine;

public abstract class Transitions_SO : ScriptableObject
{
    public State_SO fromState;
    public State_SO toState;
    public abstract bool ShouldTransition(GameObject owner, StateContext context);
}