using System.Collections;
using UnityEngine;
using EndlessHallway.Core;
using EndlessHallway.Player;
using EndlessHallway.UI;

namespace EndlessHallway.Interaction
{
    /// <summary>
    /// Trigger zone placed at the far exit of the hallway/staircase.
    /// When the player enters, it resolves ChoiceType.ProceedForward (The Exit 8 Rule B),
    /// executes screen fade transition, and loops the player back to the elevator spawn.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class FarExitTrigger : MonoBehaviour, IResettable
    {
        [Header("Spawn Reference")]
        [SerializeField] private Transform elevatorSpawnPoint;

        [Header("Transition Settings")]
        [SerializeField] private float fadeDuration = 0.8f;

        private int lastTriggeredLoop = -1;
        private bool isTransitioning = false;

        private void Start()
        {
            if (elevatorSpawnPoint == null)
            {
                var spawnObj = GameObject.Find("PlayerSpawnPoint_Elevator");
                if (spawnObj != null)
                {
                    elevatorSpawnPoint = spawnObj.transform;
                }
            }

            if (WorldStateResetter.Instance != null)
            {
                WorldStateResetter.Instance.Register(this);
            }
        }

        private void OnDestroy()
        {
            if (WorldStateResetter.Instance != null)
            {
                WorldStateResetter.Instance.Unregister(this);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (isTransitioning) return;

            int currentLoop = LoopManager.Instance != null ? LoopManager.Instance.CurrentLoop : -1;

            // Guard: a trigger zone must only fire once per loop
            if (currentLoop == lastTriggeredLoop) return;

            PlayerController player = other.GetComponent<PlayerController>() ?? other.GetComponentInParent<PlayerController>();
            if (player == null && !other.CompareTag("Player")) return;
            if (player == null) player = FindAnyObjectByType<PlayerController>();

            lastTriggeredLoop = currentLoop;
            StartCoroutine(ProceedForwardRoutine(player));
        }

        private IEnumerator ProceedForwardRoutine(PlayerController player)
        {
            isTransitioning = true;

            if (player != null) player.CanMove = false;

            // 1. Fade Out
            if (FadeController.Instance != null)
            {
                yield return StartCoroutine(FadeController.Instance.FadeOutRoutine(fadeDuration));
            }
            else
            {
                yield return new WaitForSecondsRealtime(fadeDuration);
            }

            // 2. Resolve Choice (Rule B: Proceed forward when no anomaly -> advance, else reset to 0)
            if (LoopManager.Instance != null)
            {
                LoopManager.Instance.ResolveChoice(ChoiceType.ProceedForward);
            }

            // 3. Teleport player back to elevator spawn point
            Vector3 targetPos = elevatorSpawnPoint != null ? elevatorSpawnPoint.position : new Vector3(0f, 1.0f, -1.4f);
            Quaternion targetRot = elevatorSpawnPoint != null ? elevatorSpawnPoint.rotation : Quaternion.identity;

            if (player != null)
            {
                player.Teleport(targetPos, targetRot);
            }

            yield return new WaitForSecondsRealtime(0.4f);

            // 4. Fade In
            if (FadeController.Instance != null)
            {
                yield return StartCoroutine(FadeController.Instance.FadeInRoutine(fadeDuration));
            }
            else
            {
                yield return new WaitForSecondsRealtime(fadeDuration);
            }

            if (player != null) player.CanMove = true;

            isTransitioning = false;
        }

        public void ResetToDefaultState()
        {
            isTransitioning = false;
        }
    }
}
