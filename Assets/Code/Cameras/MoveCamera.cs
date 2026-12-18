using UnityEngine;

namespace Code.Cameras
{
    public class MoveCamera : MonoBehaviour
    {
        public float moveDistance = 3f;
        public float moveSpeed = 0.5f;

        private Vector3 _startPosition;

        private void Start()
        {
            _startPosition = transform.position;
        }

        private void Update()
        {
            float offset = Mathf.Sin(Time.time * moveSpeed) * moveDistance;
            transform.position = _startPosition + new Vector3(offset, 0, 0);
        }
    }
}
