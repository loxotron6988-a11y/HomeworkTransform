using UnityEngine;

public class MoveForward : MonoBehaviour
{
    [SerializeField] private float _speed;

    private void Update()
    {
        var position = transform.position;
        position.x += _speed;
        transform.position = position;
    }
}
