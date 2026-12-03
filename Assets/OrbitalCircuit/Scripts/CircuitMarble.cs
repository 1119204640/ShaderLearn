using UnityEngine;

namespace ShaderLearn.OrbitalCircuit
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class CircuitMarble : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float acceleration = 23f;
        [SerializeField, Min(0f)] private float driveSpeed = 8.5f;

        private Rigidbody body;
        private Vector2 steering;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void Steer(Vector2 input)
        {
            steering = input;
        }

        private void FixedUpdate()
        {
            if (body.isKinematic)
                return;

            Vector3 force = new Vector3(steering.x, 0f, steering.y) * acceleration;
            Vector3 velocity = body.velocity;
            velocity.y = 0f;

            // Keep steering responsive after a bounce without cutting off its impulse.
            if (velocity.sqrMagnitude > driveSpeed * driveSpeed && Vector3.Dot(force, velocity) > 0f)
                force -= Vector3.Project(force, velocity);

            body.AddForce(force, ForceMode.Acceleration);
        }

        public void ResetPose(Vector3 position, Quaternion rotation)
        {
            steering = Vector2.zero;
            body.isKinematic = false;
            body.position = position;
            body.rotation = rotation;
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            transform.SetPositionAndRotation(position, rotation);
        }

        public void Park()
        {
            steering = Vector2.zero;
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
        }
    }
}
