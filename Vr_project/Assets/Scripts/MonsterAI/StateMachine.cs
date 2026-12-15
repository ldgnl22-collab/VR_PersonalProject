using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public IState currentState { get; private set; }

    public void InitState(IState state)
    {
        ChangeState(state);
    }

    public void UpdateState()
    {
        if (currentState != null)
        {
            currentState.UpdateState();
        }
    }

    public void ChangeState(IState state)
    {
        if (currentState != null)
        {
            currentState.ExitState();
        }
        
        currentState = state;
        currentState.EnterState();
    }
}
