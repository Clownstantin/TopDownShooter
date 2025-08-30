using UnityEngine;

namespace Core
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Transform _player;

        private Vector3 _offset;
        private Transform _transform;

        private void Start()
        {
            _transform = transform;
            _offset = _transform.position;
        }

        private void LateUpdate() => _transform.position = _player.position + _offset;
    }
}