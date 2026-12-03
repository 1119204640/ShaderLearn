using UnityEngine;
using UnityEngine.UI;

namespace ShaderLearn.OrbitalCircuit
{
    public sealed class CircuitHud : MonoBehaviour
    {
        [SerializeField] private Text clock;
        [SerializeField] private Text cellCount;
        [SerializeField] private Image[] cellPips;
        [SerializeField] private Text objective;
        [SerializeField] private Image objectiveLight;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private Text resultTitle;
        [SerializeField] private Text resultDetail;

        private static readonly Color Paper = new Color32(226, 240, 251, 255);
        private static readonly Color Dim = new Color32(42, 64, 87, 255);
        private static readonly Color Gold = new Color32(255, 196, 86, 255);
        private static readonly Color Mint = new Color32(106, 255, 204, 255);
        private static readonly Color Alert = new Color32(255, 126, 126, 255);

        private int displayedSeconds = -1;

        public void SetTime(float seconds)
        {
            int wholeSeconds = Mathf.CeilToInt(seconds);
            if (wholeSeconds == displayedSeconds)
                return;

            displayedSeconds = wholeSeconds;
            clock.text = $"{wholeSeconds / 60:00}:{wholeSeconds % 60:00}";
            clock.color = wholeSeconds <= 10 ? Alert : Paper;
        }

        public void SetCollected(int collected, int total)
        {
            cellCount.text = $"{collected} / {total}";
            for (int i = 0; i < cellPips.Length; i++)
                cellPips[i].color = i < collected ? Gold : Dim;
        }

        public void ShowObjective(string message, bool gatePowered = false)
        {
            objective.text = message;
            objectiveLight.color = gatePowered ? Mint : Gold;
        }

        public void ResetRound(float seconds, int total)
        {
            resultPanel.SetActive(false);
            ShowObjective("Move to start the timer");
            SetTime(seconds);
            SetCollected(0, total);
        }

        public void ShowResult(bool won, float seconds, int collected, int total)
        {
            resultTitle.text = won ? "Circuit cleared" : "Time expired";
            resultTitle.color = won ? Mint : Alert;
            resultDetail.text = won
                ? $"{seconds:0.0}s remaining"
                : $"{collected} of {total} energy cells collected";
            resultPanel.SetActive(true);
        }
    }
}
