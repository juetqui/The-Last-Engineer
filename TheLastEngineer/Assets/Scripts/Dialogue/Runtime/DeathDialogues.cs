using System;
using System.Collections.Generic;
using UnityEngine;

namespace DialogueSystem
{
    /// <summary>
    /// Plays a dialogue after the player dies by a given cause (laser, fall). Each cause has a list that
    /// alternates and speaks only every N deaths of that cause. The dialogue is requested on OnRespawned,
    /// which the player raises once the death screen effect is fully gone.
    /// Counters live here (per scene), never in the DialogueData.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Dialogue/Death Dialogues")]
    public class DeathDialogues : MonoBehaviour
    {
        private enum PickOrder { InOrder, RandomNoRepeat }

        [Serializable]
        private class CauseEntry
        {
            private const int DefaultEveryNDeaths = 3;

            [Tooltip("Death cause this entry answers to. Teleport (level selector) is ignored.")]
            [SerializeField] private CauseOfDeath _cause;

            [Tooltip("Dialogues that alternate between deaths of this cause.")]
            [SerializeField] private List<DialogueData> _dialogues = new List<DialogueData>();

            [Tooltip("In Order: 1, 2, 3, back to 1. Random No Repeat: random, never the same twice in a row.")]
            [SerializeField] private PickOrder _order = PickOrder.InOrder;

            [Tooltip("Speaks on deaths N, 2N, 3N... of this cause. 1 = every death.")]
            [SerializeField, Min(1)] private int _everyNDeaths = DefaultEveryNDeaths;

            [Tooltip("Also speaks on the first death of this cause, even if N is greater than 1.")]
            [SerializeField] private bool _speakOnFirstDeath = true;

            [Tooltip("Higher = higher priority against other dialogues in the DialogueManager.")]
            [SerializeField] private int _priority;

            // Parameterless so Unity's serializer runs the field initializers above.
            public CauseEntry() { }
            public CauseEntry(CauseOfDeath cause) => _cause = cause;

            public CauseOfDeath Cause => _cause;
            public List<DialogueData> Dialogues => _dialogues;
            public PickOrder Order => _order;
            public int EveryNDeaths => _everyNDeaths;
            public bool SpeakOnFirstDeath => _speakOnFirstDeath;
            public int Priority => _priority;

            [NonSerialized] public int DeathCount;
            [NonSerialized] public int LastIndex = DeathDialogueRules.NoIndex;
            [NonSerialized] public DialogueRequest Request;
        }

        [Header("References")]
        [Tooltip("Optional. Empty = PlayerController.Instance.")]
        [SerializeField] private PlayerController _player;

        [Tooltip("Optional. Empty = DialogueManager.Instance.")]
        [SerializeField] private DialogueManager _manager;

        [Header("Causes")]
        [SerializeField] private List<CauseEntry> _entries = new List<CauseEntry>
        {
            new CauseEntry(CauseOfDeath.Laser),
            new CauseEntry(CauseOfDeath.Fall),
        };

        private PlayerController _subscribedPlayer;
        // Chosen at death, played on respawn: null when this death doesn't speak.
        private CauseEntry _pendingEntry;
        private DialogueData _pendingDialogue;

        private void Start()
        {
            // In Start so PlayerController.Instance is already set by its Awake.
            _subscribedPlayer = _player != null ? _player : PlayerController.Instance;
            if (_subscribedPlayer == null)
            {
                Debug.LogWarning($"[Dialogue] '{name}': {nameof(DeathDialogues)} has no PlayerController in the scene.", this);
                return;
            }

            _subscribedPlayer.OnDiedBy += HandleDied;
            _subscribedPlayer.OnRespawned += HandleRespawned;
        }

        private void OnDestroy()
        {
            if (_subscribedPlayer == null) return;
            _subscribedPlayer.OnDiedBy -= HandleDied;
            _subscribedPlayer.OnRespawned -= HandleRespawned;
        }

        private void HandleDied(CauseOfDeath cause)
        {
            ClearPending();
            if (cause == CauseOfDeath.Teleport) return;

            CauseEntry entry = FindEntry(cause);
            if (entry == null) return;

            entry.DeathCount++;
            if (!DeathDialogueRules.ShouldSpeak(entry.DeathCount, entry.EveryNDeaths, entry.SpeakOnFirstDeath)) return;

            int index = PickIndex(entry);
            if (index == DeathDialogueRules.NoIndex) return;

            entry.LastIndex = index;
            DialogueData dialogue = entry.Dialogues[index];
            if (dialogue == null)
            {
                Debug.LogWarning($"[Dialogue] '{name}': empty slot {index} in the {cause} death dialogues.", this);
                return;
            }

            _pendingEntry = entry;
            _pendingDialogue = dialogue;
        }

        private void HandleRespawned()
        {
            if (_pendingEntry == null) return;

            CauseEntry entry = _pendingEntry;
            DialogueData dialogue = _pendingDialogue;
            ClearPending();

            DialogueManager manager = _manager != null ? _manager : DialogueManager.Instance;
            if (manager == null)
            {
                Debug.LogError($"[Dialogue] '{name}': no DialogueManager in the scene.", this);
                return;
            }

            // One request per cause, reused between deaths to avoid garbage.
            if (entry.Request == null) entry.Request = new DialogueRequest(dialogue, entry.Priority, false, this);
            entry.Request.Data = dialogue;
            entry.Request.Priority = entry.Priority;
            manager.Request(entry.Request);
        }

        private int PickIndex(CauseEntry entry)
        {
            int count = entry.Dialogues.Count;
            return entry.Order == PickOrder.RandomNoRepeat
                ? DeathDialogueRules.NextRandom(entry.LastIndex, count, UnityEngine.Random.value)
                : DeathDialogueRules.NextInOrder(entry.LastIndex, count);
        }

        private CauseEntry FindEntry(CauseOfDeath cause)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                if (_entries[i] != null && _entries[i].Cause == cause) return _entries[i];
            }
            return null;
        }

        private void ClearPending()
        {
            _pendingEntry = null;
            _pendingDialogue = null;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                CauseEntry entry = _entries[i];
                if (entry == null) continue;

                if (entry.Cause == CauseOfDeath.Teleport)
                    Debug.LogWarning($"[Dialogue] '{name}': entry {i} uses Teleport, which never speaks.", this);

                for (int j = i + 1; j < _entries.Count; j++)
                {
                    if (_entries[j] != null && _entries[j].Cause == entry.Cause)
                        Debug.LogWarning($"[Dialogue] '{name}': entries {i} and {j} share the cause {entry.Cause}; only {i} is used.", this);
                }
            }
        }
#endif
    }
}
