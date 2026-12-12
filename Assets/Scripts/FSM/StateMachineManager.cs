using UnityEngine;
public class StateMachineManager : MonoBehaviour
{
    public StateMachine_SO stateMachine_SO;
    State_SO currentState;
    StateContext context;
    void Start()
    {
        LevelManager levelManager = GameObject.FindWithTag("LevelManager").GetComponent<LevelManager>();
        if(levelManager == null) throw new System.Exception("LevelManager not found.");
        context = new StateContext(levelManager);
        currentState = stateMachine_SO.initialState;
        currentState.Enter(gameObject, context);
    }
    void Update()
    {
        foreach (var transition in stateMachine_SO.transitions_SO)
        {
            if(currentState != transition.fromState) continue;
            //check if we need to transition 
            if(transition.ShouldTransition(gameObject, context))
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