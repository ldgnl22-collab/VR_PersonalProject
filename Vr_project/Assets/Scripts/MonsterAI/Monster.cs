using UnityEditor.Animations;
using UnityEngine;

public class Monster : MonoBehaviour
{
    public StateMachine StateMachine { get; private set; }
    public IdleState IdleState { get; private set; }
    public ChaseState ChaseState { get; private set; }
    public ReturnState ReturnState { get; private set; }
    public AttackState AttackState { get; private set; }

    private Transform _playerTr;
    private Animator _animator;
    [field: SerializeField] public StateType _stateType { get; set; }
    
    private Vector3 _startPos;

    private void Awake()
    {
        Init();
        StateMachine.InitState(IdleState);
    }

    private void Update()
    {
        StateMachine.UpdateState();

        ChangeAnim(_stateType);
    }

    private void ChangeAnim(StateType stateType)
    {
        _animator.SetInteger("State", (int)stateType);
    }

    public Vector3 StartPos()
    {
        return _startPos;
    }

    public float PlayerDistance()
    {
        float dis = Vector3.Distance(transform.position, _playerTr.position);
        
        return dis;
    }

    public Vector3 PlayerDirection()
    {
        Vector3 dir = _playerTr.position - transform.position;
        
        return dir;
    }
    
    private void Init()
    {
        StateMachine = new();
        IdleState = new IdleState(this);
        ChaseState = new ChaseState(this);
        ReturnState = new ReturnState(this);
        AttackState = new AttackState(this);
        
        _animator = GetComponent<Animator>();
        
        _playerTr = PlayerController.Instance.transform;
        _startPos = transform.position;
    }
}
