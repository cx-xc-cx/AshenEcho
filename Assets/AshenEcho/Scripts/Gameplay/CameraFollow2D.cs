using UnityEngine;

namespace AshenEcho.Gameplay
{
    public sealed class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector2 minimum = new Vector2(-9f, -1f);
        [SerializeField] private Vector2 maximum = new Vector2(9f, 2f);
        [SerializeField, Min(0f)] private float smoothTime = 0.12f;
        private Vector3 velocity;

        public void Configure(Transform configuredTarget, Vector2 min, Vector2 max)
        {
            target = configuredTarget;
            minimum = min;
            maximum = max;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desired = new Vector3(
                Mathf.Clamp(target.position.x, minimum.x, maximum.x),
                Mathf.Clamp(target.position.y + 1f, minimum.y, maximum.y),
                transform.position.z);
            transform.position = Vector3.SmoothDamp(
                transform.position,
                desired,
                ref velocity,
                smoothTime);
        }
    }
}
