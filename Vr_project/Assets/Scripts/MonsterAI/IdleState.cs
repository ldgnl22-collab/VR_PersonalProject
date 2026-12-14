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
        Debug.Log($"MonsterAI Idle Enter State");
    }
    
    public void UpdateState()
    {
        
    }

    public void ExitState()
    {
        Debug.Log($"MonsterAI Idle Exit State");
    }
}
