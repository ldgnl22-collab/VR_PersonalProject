using UnityEngine;
using UnityEngine.InputSystem;

public class CubeInputController : MonoBehaviour
{
    [SerializeField] private InputAction _primaryButtonAction;
    [SerializeField] private InputActionReference _triggerValueReference;
    [SerializeField] private InputActionReference _thumbstickReference;
    [SerializeField] private float _moveSpeed = 1f;
    
    private Renderer _renderer;
    private Vector3 _startScale;
    private bool _isRed;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _startScale = transform.localScale;
    }

    private void OnEnable()
    {
        _primaryButtonAction.Enable();
    }

    private void Update()
    {
        ChangeColor();
        ChangeSize();
        Move();
    }

    private void OnDisable()
    {
        _primaryButtonAction.Disable();
    }

    private void ChangeColor()
    {
        if (!_primaryButtonAction.WasPressedThisFrame())
        {
            return;
        }
        
        // 여기에 _isRed를 뒤집고, _isRed이면 빨간색,
        // 아니면 흰색을 _renderer.material.color에 넣는 코드를 씁니다.
        
        _isRed = !_isRed;
        
        if (_isRed)
        {
            _renderer.material.color = Color.red;
        }
        else
        {
            _renderer.material.color = Color.white;
        }
    }

    private void ChangeSize()
    {
        // 여기에 트리거 값을 float로 읽고,
        // _startScale에 (1 + 트리거 값)을 곱해 transform.localScale에 넣는 코드를 씁니다.
        
        float triggerValue = _triggerValueReference.action.ReadValue<float>();

        transform.localScale = _startScale * (1 + triggerValue);
    }

    private void Move()
    {
        // 여기에 썸스틱 값을 Vector2로 읽고, x는 x로, y는 z로
        // 넣은 방향으로 1초에 _moveSpeed만큼 움직이는 코드를 씁니다.
        
        Vector2 thumstick = _thumbstickReference.action.ReadValue<Vector2>();
        Vector3 dir = new Vector3(thumstick.x, 0f, thumstick.y).normalized;
        
        transform.Translate(dir * _moveSpeed * Time.deltaTime);
    }
}
