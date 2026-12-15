using UnityEngine;

public class AttackState : IState
{
    private Monster _monster;
    
    private float _elapsedTime;

    public AttackState(Monster monster)
    {
        _monster = monster;
    }

    public void EnterState()
    {
        _monster._stateType = StateType.Attack;
    }
    
    public void UpdateState()
    {
        if (_monster.PlayerDistance() > 2f && _monster.PlayerDistance() <= 6f)
        {
            Debug.Log($"Chase");
            _monster.StateMachine.ChangeState(_monster.ChaseState);
            _elapsedTime = 0f;
        }

        Attack();
    }

    public void ExitState()
    {
    }

    private void Attack()
    {
        _elapsedTime += Time.deltaTime;

        if (_elapsedTime >= 1.2f)
        {
            Debug.Log("공격");
            _monster._stateType = StateType.Attack;
            _elapsedTime = 0f;
        }
        
        Quaternion rot = Quaternion.LookRotation(_monster.PlayerDirection());
        _monster.transform.rotation = Quaternion.Slerp(_monster.transform.rotation, rot, 0.5f);
    }
}
