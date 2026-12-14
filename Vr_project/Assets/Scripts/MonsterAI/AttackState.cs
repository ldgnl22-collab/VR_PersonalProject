using UnityEngine;

public class AttackState : IState
{
    private Monster _monster;

    public AttackState(Monster monster)
    {
        _monster = monster;
    }

    public void EnterState()
    {
        Debug.Log($"Attack State");
    }
    
    public void UpdateState()
    {
        
    }

    public void ExitState()
    {
        
    }
}
