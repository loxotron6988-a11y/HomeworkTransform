using UnityEngine;

public class LocalMoveForward : MonoBehaviour
{
    [SerializeField] private float _speed;

    private void Update()
    {
        var position = transform.forward;
        transform.position += position * _speed;
    }
}
