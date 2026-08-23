using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Island.version_0.Scripts
{
    [Serializable]
    public class TilePicker
    {
        [SerializeField] private Camera _camera;

        private InputActions _actions;

        private Ray ray => _camera.ScreenPointToRay(_actions.UI.MousePosition.ReadValue<Vector2>());

        public void Init(InputActions actions)
        {
            _actions = actions;
        }
        public void Enable()
        {
            if (_actions != null)
            {
                _actions.UI.LeftClick.performed += OnLeftClick;


            }
            else
            {
                throw new Exception($"{this.GetType()} is not initialized, but you are trying to enable it");
            }
        }
        public void Disable()
        {
            if (_actions != null)
            {
                _actions.UI.LeftClick.performed -= OnLeftClick;


            }
            else
            {
                throw new Exception($"{this.GetType()} is not initialized, but you are trying to disable it");
            }
        }

        private void OnLeftClick(InputAction.CallbackContext context)
        {
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);
            if(hit.collider != null && hit.collider.GetComponent<TileObject>() != null)
            {
                TileObject tileObject = hit.collider.GetComponent<TileObject>();
                {
                    Debug.Log(tileObject.transform.position);
                }
            }
        }
    }
}