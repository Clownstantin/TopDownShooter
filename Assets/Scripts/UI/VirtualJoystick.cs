using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [Header("Joystick Settings")]
        [SerializeField] private RectTransform _joystickBackground;
        [SerializeField] private RectTransform _joystickHandle;
        [SerializeField] private float _handleRange = 50f;
        [SerializeField] private float _deadZone = 0.1f;

        public event Action<Vector2> OnJoystickMoved;

        private Vector2 _inputVector = Vector2.zero;
        private Vector2 _joystickPosition = Vector2.zero;
        private Camera _camera;

        private void Start()
        {
            _camera = Camera.main;
            if (_camera == null)
                _camera = FindFirstObjectByType<Camera>();

            // Store initial position
            _joystickPosition = _joystickBackground.anchoredPosition;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            // Reset joystick
            _inputVector = Vector2.zero;
            _joystickHandle.anchoredPosition = Vector2.zero;
            OnJoystickMoved?.Invoke(Vector2.zero);
        }

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 position = Vector2.zero;

            // Get the position relative to the joystick background
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _joystickBackground,
                eventData.position,
                _camera,
                out position))
            {
                // Normalize the position
                position.x /= _joystickBackground.sizeDelta.x;
                position.y /= _joystickBackground.sizeDelta.y;

                // Apply dead zone
                float magnitude = position.magnitude;
                if (magnitude < _deadZone)
                {
                    _inputVector = Vector2.zero;
                }
                else
                {
                    // Normalize and clamp to unit circle
                    _inputVector = position.magnitude > 1f ? position.normalized : position;
                }

                // Move the handle
                Vector2 handlePosition = _inputVector * _handleRange;
                _joystickHandle.anchoredPosition = handlePosition;

                // Send input event
                OnJoystickMoved?.Invoke(_inputVector);
            }
        }

        public Vector2 GetInputVector() => _inputVector;

        public void SetInputVector(Vector2 input)
        {
            _inputVector = Vector2.ClampMagnitude(input, 1f);
            _joystickHandle.anchoredPosition = _inputVector * _handleRange;
            OnJoystickMoved?.Invoke(_inputVector);
        }
    }
}
