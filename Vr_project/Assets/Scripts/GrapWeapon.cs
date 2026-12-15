using UnityEngine;

public class GrapWeapon : MonoBehaviour
{
    [SerializeField] private Transform _handPos;
    [SerializeField] private bool _isSelected;
    [SerializeField] private bool _isGrabed;
    [SerializeField] private bool _isFocus;
    [SerializeField] private bool _isParringState;
    [SerializeField] private bool _isAttack;
    
    private Rigidbody _rb;
    
    public bool IsParraing => _isParringState;
    public bool IsAttack => _isAttack;

    private void Awake()
    {
        Init();
    }
    
    private void Update()
    {
        AttackChecker();
        GrabChecker();
        ParringChecker();
    }

    private void AttackChecker()
    {
        if (_rb.linearVelocity.magnitude >= 1f && _isGrabed)
        {
            _isAttack = true;
        }
        else
        {
            _isAttack = false;
        }
    }

    private void GrabChecker()
    {
        if (!_isSelected || _isParringState)
        {
            return;
        }

        float dis = Vector3.Distance(_handPos.position, transform.position);
        if ((dis <= 0.1f) && _isSelected)
        {
            _isGrabed = true;
        }
        else
        {
            _isGrabed = false;
        }
    }

    private void ParringChecker()
    {
        if (!_isParringState)
        {
            return;
        }

        _rb.constraints = RigidbodyConstraints.FreezeAll;
        _handPos.position = _rb.position;
        _handPos.rotation = _rb.rotation;
    }

    public void ChangeSelected()
    {
        _isSelected = !_isSelected;

        if (!_isSelected)
        {
            _isParringState = false;
            _isGrabed = false;
        }
    }
    
    public void ParringEnter()
    {
        if (!_isGrabed)
        {
            return;
        }
        
        _isParringState = true;
    }

    public void ParringExit()
    {
        if (_isParringState)
        {
            _isParringState = false;
        }
    }

    private void Init()
    {
        _rb = GetComponent<Rigidbody>();
    }
}
