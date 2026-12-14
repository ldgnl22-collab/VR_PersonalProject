using UnityEngine;

public class Bullet : MonoBehaviour
{
    private float _speed = 5f;

    private void OnEnable()
    {
        Destroy(gameObject, 2f);
    }
    
    private void Update()
    {
        transform.Translate(Vector3.forward * _speed * Time.deltaTime);
    }
}
