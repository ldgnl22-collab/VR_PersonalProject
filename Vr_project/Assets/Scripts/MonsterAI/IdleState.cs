using UnityEngine;

public class IdleState : IState
{
    private Monster _monster;

    public IdleState(Monster monster)
    {
        _monster = monster;
    }
    
    public void EnterState()
    {
        _monster._stateType = StateType.Idle;
    }
    
    public void UpdateState()
    {
        if (_monster.PlayerDistance() > 2f && _monster.PlayerDistance() <= 6f)
        {
            Debug.Log($"Chase");
            _monster.StateMachine.ChangeState(_monster.ChaseState);
        }
    }

    public void ExitState()
    {
    }
}
