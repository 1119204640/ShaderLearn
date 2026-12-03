using UnityEngine;

namespace ShaderLearn.OrbitalCircuit
{
    public sealed class CircuitGate : MonoBehaviour
    {
        [SerializeField] private OrbitalCircuitGame game;
        [SerializeField] private Renderer ring;
        [SerializeField] private Material lockedMaterial;
        [SerializeField] private Material poweredMaterial;

        public void SetPowered(bool powered)
        {
            ring.sharedMaterial = powered ? poweredMaterial : lockedMaterial;
        }

        private void OnTriggerStay(Collider other)
        {
            if (other.attachedRigidbody && other.attachedRigidbody.TryGetComponent<CircuitMarble>(out _))
                game.EnterGate();
        }
    }
}
