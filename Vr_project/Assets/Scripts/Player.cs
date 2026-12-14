using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private bool _isParring;
    [SerializeField] private InputActionReference _parringInput;
    
    public bool IsParring => _isParring;
    
    
}
