using UnityEngine;

[CreateAssetMenu(menuName = "FSM_Monster/StateMachine")]
public class StateMachine_SO : ScriptableObject{
    public State_SO initialState;
    public Transitions_SO[] transitions_SO;
}