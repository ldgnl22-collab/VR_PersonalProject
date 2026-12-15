using UnityEngine;

public class GrapWeapon : MonoBehaviour
{
    [SerializeField] private Transform _handPos;
    [SerializeField] private bool _isSelected;
    [SerializeField] private bool _isGrabed;
    [SerializeField] private bool _isFocus;
    [SerializeField] private bool _isParringState;
    
    private Rigidbody _rb;
    
    public bool IsGrabed => _isGrabed;

    private void Awake()
    {
        Init();
    }
    
    private void Update()
    {
        GrabChecker();
        ParringChecker();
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
