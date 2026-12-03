using UnityEngine;

namespace ShaderLearn.OrbitalCircuit
{
    public sealed class CircuitBumper : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float kickSpeed = 7f;

        private void OnCollisionEnter(Collision collision)
        {
            Rigidbody body = collision.rigidbody;
            if (!body || !body.TryGetComponent<CircuitMarble>(out _))
                return;

            Vector3 away = body.worldCenterOfMass - transform.position;
            away.y = 0f;
            away.Normalize();

            float outwardSpeed = Vector3.Dot(body.velocity, away);
            body.AddForce(away * Mathf.Max(0f, kickSpeed - outwardSpeed), ForceMode.VelocityChange);
        }
    }
}
