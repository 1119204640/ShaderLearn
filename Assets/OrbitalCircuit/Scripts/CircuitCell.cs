using UnityEngine;

namespace ShaderLearn.OrbitalCircuit
{
    public sealed class CircuitCell : MonoBehaviour
    {
        [SerializeField] private OrbitalCircuitGame game;
        [SerializeField] private Transform core;
        [SerializeField] private float phase;

        private Vector3 restingPosition;

        private void Awake()
        {
            restingPosition = core.localPosition;
        }

        private void Update()
        {
            float time = Time.time;
            core.localPosition = restingPosition + Vector3.up * (0.11f * Mathf.Sin(time * 3f + phase));
            core.localRotation = Quaternion.Euler(35f, time * 85f + phase * 60f, 35f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.attachedRigidbody && other.attachedRigidbody.TryGetComponent<CircuitMarble>(out _))
                game.Collect(this);
        }
    }
}
