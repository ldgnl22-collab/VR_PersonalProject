using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Interaction.Toolkit.Inputs;

public class Movement : MonoBehaviour
{
    [SerializeField] private GameObject _originXR;
    
    [SerializeField] private InputActionProperty m_LeftStickInput;
    [SerializeField] private InputActionProperty m_RightStickInput;
    
    private Vector2 m_LeftStick;
    private Vector2 m_RightStick;
    

    private void OnEnable()
    {
        ActivateInputActions();
        BindEventController();
    }

    private void Update()
    {
        LeftStickMovement();
    }

    private void OnDisable()
    {
        DeactivateInputActions();
        UnbindEventController();
    }
    
    private void OnLeftStick(InputAction.CallbackContext context)
    {
        m_LeftStick = context.ReadValue<Vector2>();
    }

    private void LeftStickMovement()
    {
        Vector3 dir = new Vector3(m_LeftStick.x, 0, m_LeftStick.y).normalized;
        
        _originXR.transform.position += dir * 5f * Time.deltaTime;
    }

    private void BindEventController()
    {
        m_LeftStickInput.action.performed += OnLeftStick;
        m_LeftStickInput.action.canceled += OnLeftStick;
    }

    private void UnbindEventController()
    {
        m_LeftStickInput.action.performed -= OnLeftStick;
        m_LeftStickInput.action.canceled -= OnLeftStick;
    }

    private void ActivateInputActions()
    {
        m_LeftStickInput.action.Enable();
    }

    private void DeactivateInputActions()
    {
        m_LeftStickInput.action.Disable();
    }
}
