using UnityEngine;

public class ChaseState : IState
{
    private Monster _monster;

    public ChaseState(Monster monster)
    {
        _monster = monster;
    }

    public void EnterState()
    {
        _monster._stateType = StateType.Run;
    }
    
    public void UpdateState()
    {
        if (_monster.PlayerDistance() <= 2f)
        {
            Debug.Log($"Attack");
            _monster.StateMachine.ChangeState(_monster.AttackState);
        }
        else if (_monster.PlayerDistance() > 6f)
        {
            Debug.Log($"Return");
            _monster.StateMachine.ChangeState(_monster.ReturnState);
        }

        Run();
    }

    public void ExitState()
    {
    }

    private void Run()
    {
        Vector3 dir = _monster.PlayerDirection();
        
        _monster.transform.position += dir.normalized * 2f * Time.deltaTime;
        
        Quaternion rot = Quaternion.LookRotation(_monster.PlayerDirection());
        _monster.transform.rotation = Quaternion.Slerp(_monster.transform.rotation, rot, 0.5f);
    }
}
