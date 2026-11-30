using System;
using UnityEngine;
using EndlessHallway.Anomaly;

namespace EndlessHallway.Core
{
    public enum ChoiceType
    {
        ReturnToElevator,
        ProceedForward
    }

    /// <summary>
    /// Coordinates loop progression, anomaly deduction rule verification (The Exit 8 rule),
    /// and notifies systems to reset or apply anomalies.
    /// </summary>
    public class LoopManager : MonoBehaviour
    {
        public static LoopManager Instance { get; private set; }

        public const int ENDING_LOOP_INDEX = 7;

        [Header("Loop Tracking")]
        [SerializeField] private int currentLoop = 0;
        public int CurrentLoop => currentLoop;

        public event Action<int> OnLoopChanged;
        public event Action OnLoopReset;

        private int lastResolvedLoop = -1;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            // Initialize Loop 0 at game start
            ApplyCurrentLoopState();
        }

        /// <summary>
        /// Evaluates player choice against the Exit 8 deduction rule:
        /// Rule A: Anomaly active in current loop AND player returned to elevator -> Correct! Advance loop.
        /// Rule B: No anomaly active in current loop AND player proceeded through far exit -> Correct! Advance loop.
        /// Any other combination is incorrect and resets progress back to Loop 0.
        /// </summary>
        public void ResolveChoice(ChoiceType choice)
        {
            if (lastResolvedLoop == currentLoop)
            {
                Debug.LogWarning($"[LoopManager] Choice {choice} ignored: Loop {currentLoop} has already been resolved.");
                return;
            }
            lastResolvedLoop = currentLoop;

            bool hasAnomaly = IsAnomalyActiveInCurrentLoop();
            bool isCorrect = false;

            if (hasAnomaly && choice == ChoiceType.ReturnToElevator)
            {
                // Rule A: Anomaly present, player noticed and returned to elevator
                isCorrect = true;
            }
            else if (!hasAnomaly && choice == ChoiceType.ProceedForward)
            {
                // Rule B: No anomaly, player verified hallway is clear and proceeded forward
                isCorrect = true;
            }

            if (isCorrect)
            {
                Debug.Log($"[LoopManager] Exit 8 Rule Check PASSED! Choice: {choice}, HasAnomaly: {hasAnomaly}. Advancing from Loop {currentLoop} to Loop {currentLoop + 1}.");
                AdvanceLoop();
            }
            else
            {
                Debug.Log($"[LoopManager] Exit 8 Rule Check FAILED! Choice: {choice}, HasAnomaly: {hasAnomaly}. Resetting progress to Loop 0.");
                ResetLoop(0);
            }
        }

        /// <summary>
        /// Queries the active LoopConfigSO to determine if any anomalies are configured for the current loop.
        /// </summary>
        public bool IsAnomalyActiveInCurrentLoop()
        {
            if (AnomalyManager.Instance != null)
            {
                LoopConfigSO config = AnomalyManager.Instance.GetConfigForLoop(currentLoop);
                if (config != null && config.activeAnomalies != null)
                {
                    return config.activeAnomalies.Exists(a => a != null);
                }
            }
            return false;
        }

        /// <summary>
        /// Increments the loop and refreshes the world. Called by ElevatorController or FarExitTrigger upon resolving a correct choice.
        /// </summary>
        public void AdvanceLoop()
        {
            lastResolvedLoop = -1;
            currentLoop++;
            Debug.Log($"[LoopManager] Advancing to Loop {currentLoop}");

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.SaveCheckpoint(currentLoop);
            }

            ApplyCurrentLoopState();
        }

        /// <summary>
        /// Resets the loop to 0 or a target loop (e.g. for denial ending or debug testing).
        /// </summary>
        public void ResetLoop(int targetLoop = 0)
        {
            lastResolvedLoop = -1;
            currentLoop = targetLoop;
            Debug.Log($"[LoopManager] Resetting to Loop {currentLoop}");
            OnLoopReset?.Invoke();
            ApplyCurrentLoopState();
        }

        private void ApplyCurrentLoopState()
        {
            // 1. Reset dynamic world elements (doors closed, interactive objects returned to base state)
            if (WorldStateResetter.Instance != null)
            {
                WorldStateResetter.Instance.ResetWorldState();
            }

            // 2. Apply anomalies specific to this loop
            if (AnomalyManager.Instance != null)
            {
                AnomalyManager.Instance.ApplyLoop(currentLoop);
            }

            // 3. Notify listeners
            OnLoopChanged?.Invoke(currentLoop);
        }
    }
}
