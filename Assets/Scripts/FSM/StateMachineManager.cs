using UnityEngine;
public class StateMachineManager : MonoBehaviour
{
    public StateMachine_SO stateMachine_SO;
    State_SO currentState;
    StateContext context;
    void Start()
    {
        context = new StateContext();
        currentState = stateMachine_SO.initialState;
        currentState.Enter(gameObject, context);
    }
    void Update()
    {
        foreach (var transition in stateMachine_SO.transitions_SO)
        {
            //check if we need to transition 
            if(transition.ShouldTransition(gameObject, context) && currentState == transition.fromState)
            {
                currentState.Exit(gameObject, context);
                currentState = transition.toState;
                currentState.Enter(gameObject, context);
                return;
            }

        }
        currentState?.UpdateState(gameObject, context);
        
    }
}