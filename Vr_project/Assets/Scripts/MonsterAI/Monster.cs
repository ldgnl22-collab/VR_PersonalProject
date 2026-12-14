using UnityEngine;

public class Monster : MonoBehaviour
{
    public StateMachine StateMachine {get; private set;}
    private IdleState _idleState;
    private RunState _runState;
    private AttackState _attackState;
    
    

    private void Awake()
    {
        Init();
        StateMachine.InitState(_idleState);
    }

    private void Start()
    {
        StateMachine.ChangeState(_attackState);
    }
    
    private void Init()
    {
        StateMachine = new StateMachine();
        _idleState = new IdleState(this);
        _runState = new RunState(this);
        _attackState = new AttackState(this);
    }
}
