using System;
using System.Collections.Generic;
using UnityEngine;

namespace EndlessHallway.Story
{
    /// <summary>
    /// Specifies the behavioral mode and manifestation posture of The Observer (Elias Voss).
    /// </summary>
    public enum ObserverBehaviour
    {
        Hidden,
        GlimpseFar,
        GlimpseMirror,
        DoorwayLurk,
        Stalking,
        Aggressive,
        PassiveWaiting
    }

    /// <summary>
    /// Flags indicating narrative ending eligibility and climax states for this loop.
    /// </summary>
    [System.Flags]
    public enum EndingFlags
    {
        None = 0,
        CanTriggerAcceptance = 1 << 0,
        CanTriggerErosion = 1 << 1,
        ClimaxLoop = 1 << 2
    }

    /// <summary>
    /// Narrative specification and story metadata for a specific loop in The Endless Hallway.
    /// Bridges the environmental horror beats, clues, audio cues, and Observer entity states.
    /// </summary>
    [CreateAssetMenu(fileName = "LoopStoryData_00", menuName = "Endless Hallway/Story/Loop Story Data")]
    public class LoopStoryData : ScriptableObject
    {
        [Header("Loop Identification")]
        [Tooltip("The loop index this story data belongs to (0 to 7).")]
        public int loopIndex = 0;

        [Header("Narrative Beat")]
        [TextArea(3, 8)]
        [Tooltip("The primary psychological and environmental horror beat occurring in this loop.")]
        public string horrorBeat;

        [Header("Evidence & Clues")]
        [Tooltip("Keys / IDs of clue objects, documents, or environmental evidence discovered in this loop.")]
        public List<string> clueIds = new List<string>();

        [Header("Audio Key")]
        [Tooltip("The audio asset key, clip name, or soundscape identifier for this loop's ambience/stinger.")]
        public string ambientAudioKey;

        [Header("Observer State")]
        [Tooltip("The behavioral state of The Observer (Elias Voss) during this loop.")]
        public ObserverBehaviour observerBehaviour = ObserverBehaviour.Hidden;

        [Header("Ending Flags")]
        [Tooltip("Bitmask flags indicating whether this loop can trigger game endings.")]
        public EndingFlags endingFlags = EndingFlags.None;

        [Header("Player-Facing Reveal")]
        [TextArea(2, 6)]
        [Tooltip("The narrative truth or realization uncovered by the player upon completing or surviving this loop.")]
        public string playerFacingReveal;

        public bool HasEndingFlag(EndingFlags flag) => (endingFlags & flag) != 0;
    }
}
