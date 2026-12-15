using UnityEngine;

public class ReturnState : IState
{
    private Monster _monster;

    public ReturnState(Monster monster)
    {
        _monster = monster;
    }

    public void EnterState()
    {
        _monster._stateType = StateType.Run;
    }
    
    public void UpdateState()
    {
        if (Vector3.Distance(_monster.StartPos(), _monster.transform.position) <= 0.1f)
        {
            Debug.Log($"Idle");
            _monster.StateMachine.ChangeState(_monster.IdleState);
        }

        Return();
    }

    public void ExitState()
    {
    }

    private void Return()
    {
        Vector3 dir = _monster.transform.position - _monster.StartPos().normalized;
        
        _monster.transform.position += dir.normalized * 2f * Time.deltaTime;
        
        Quaternion rot = Quaternion.LookRotation(_monster.PlayerDirection());
        _monster.transform.rotation = Quaternion.Slerp(_monster.transform.rotation, rot, 0.5f);
    }
}