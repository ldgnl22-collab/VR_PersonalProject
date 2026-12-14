using UnityEngine;

public class GrapGun : MonoBehaviour
{
    [SerializeField] private Transform _handPos;
    
    [SerializeField] private bool _isSelected;
    
    public bool IsGraped => _isSelected;
    
    private void Update()
    {
        TakeGun();
    }

    public void TakeGun()
    {
        if (!_isSelected)
        {
            return;
        }
        
        transform.position = _handPos.position;
        transform.rotation = _handPos.rotation;
    }

    public void ChangeSelected()
    {
        _isSelected = !_isSelected;
    }

    public void ParringEnter()
    {
        
    }

    public void ParringExit()
    {

    }
}
