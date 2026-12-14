using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public IState currentState { get; private set; }

    public void InitState(IState state)
    {
        ChangeState(state);
    }

    private void Update()
    {
        UpdateState();
    }

    private void UpdateState()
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
