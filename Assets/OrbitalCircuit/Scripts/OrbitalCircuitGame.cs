using UnityEngine;

namespace ShaderLearn.OrbitalCircuit
{
    public sealed class OrbitalCircuitGame : MonoBehaviour
    {
        private enum RoundState { Ready, Running, Won, Lost }

        [SerializeField] private CircuitMarble marble;
        [SerializeField] private CircuitCell[] cells;
        [SerializeField] private CircuitGate gate;
        [SerializeField] private CircuitHud hud;
        [SerializeField] private Camera arenaCamera;
        [SerializeField, Min(1f)] private float roundSeconds = 45f;

        private Vector3 startPosition;
        private Quaternion startRotation;
        private RoundState state;
        private float timeLeft;
        private int collected;

        private void Start()
        {
            startPosition = marble.transform.position;
            startRotation = marble.transform.rotation;
            Restart();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Restart();
                return;
            }

            if (state == RoundState.Won || state == RoundState.Lost)
                return;

            Vector2 input = Vector2.ClampMagnitude(
                new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);

            if (state == RoundState.Ready && input.sqrMagnitude > 0f)
            {
                state = RoundState.Running;
                hud.ShowObjective($"Collect all {cells.Length} energy cells");
            }

            marble.Steer(input);
            if (state != RoundState.Running)
                return;

            timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
            hud.SetTime(timeLeft);
            if (timeLeft <= 0f)
                Finish(false);
        }

        private void LateUpdate()
        {
            // Fit the board inside both the wide and the 4:3 Game views.
            arenaCamera.orthographicSize = Mathf.Max(8.7f, 13.8f / arenaCamera.aspect);
        }

        public void Collect(CircuitCell cell)
        {
            if (state != RoundState.Running || !cell.gameObject.activeSelf)
                return;

            cell.gameObject.SetActive(false);
            collected++;
            hud.SetCollected(collected, cells.Length);

            if (collected == cells.Length)
            {
                gate.SetPowered(true);
                hud.ShowObjective("Gate open. Roll into the green ring.", true);
            }
        }

        public void EnterGate()
        {
            if (state == RoundState.Running && collected == cells.Length)
                Finish(true);
        }

        public void Restart()
        {
            state = RoundState.Ready;
            timeLeft = roundSeconds;
            collected = 0;

            marble.ResetPose(startPosition, startRotation);
            foreach (CircuitCell cell in cells)
                cell.gameObject.SetActive(true);

            gate.SetPowered(false);
            hud.ResetRound(roundSeconds, cells.Length);
        }

        private void Finish(bool won)
        {
            state = won ? RoundState.Won : RoundState.Lost;
            marble.Park();
            hud.ShowResult(won, timeLeft, collected, cells.Length);
        }
    }
}
