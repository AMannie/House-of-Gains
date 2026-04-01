using System.Collections.Generic;
using UnityEngine;

namespace HouseOfGains.World
{
    [DisallowMultipleComponent]
    public class MiniGameSelectionManager : MonoBehaviour
    {
        [Header("Candidate minigames")]
        [SerializeField] private MiniGameDescriptor[] miniGameCandidates;

        [Header("Selection settings")]
        [SerializeField] private bool findAllDescriptorsAutomatically = true;
        [SerializeField] private bool deactivateAllCandidatesBeforeSelection = true;
        [SerializeField] private bool selectOnStart = true;

        private void Awake()
        {
            if (findAllDescriptorsAutomatically)
            {
                miniGameCandidates = FindObjectsOfType<MiniGameDescriptor>();
            }
        }

        private void Start()
        {
            if (selectOnStart)
            {
                SelectThreeMiniGames();
            }
        }

        [ContextMenu("Select Three MiniGames")]
        public void SelectThreeMiniGames()
        {
            if (miniGameCandidates == null || miniGameCandidates.Length == 0)
            {
                Debug.LogWarning("[MiniGameSelectionManager] No MiniGameDescriptor candidates found.");
                return;
            }

            var allCandidates = new List<MiniGameDescriptor>(miniGameCandidates);
            allCandidates.RemoveAll(descriptor => descriptor == null);

            if (allCandidates.Count == 0)
            {
                Debug.LogWarning("[MiniGameSelectionManager] No valid MiniGameDescriptor candidates found.");
                return;
            }

            if (deactivateAllCandidatesBeforeSelection)
            {
                foreach (var candidate in allCandidates)
                {
                    candidate.gameObject.SetActive(false);
                    candidate.isSelected = false;
                }
            }

            var selected = new List<MiniGameDescriptor>();

            MiniGameDescriptor skillCandidate = PickRandom(allCandidates, MiniGameCategory.Skill);
            MiniGameDescriptor luckCandidate = PickRandom(allCandidates, MiniGameCategory.Luck);

            if (skillCandidate != null) selected.Add(skillCandidate);
            if (luckCandidate != null) selected.Add(luckCandidate);

            var remaining = new List<MiniGameDescriptor>(allCandidates);
            foreach (var chosen in selected)
            {
                remaining.Remove(chosen);
            }

            MiniGameDescriptor thirdCandidate = PickRandom(remaining);

            if (thirdCandidate != null) selected.Add(thirdCandidate);

            if (skillCandidate == null || luckCandidate == null)
            {
                Debug.LogWarning("[MiniGameSelectionManager] Failed to select at least one Luck and one Skill minigame. Selected whatever was available.");
            }

            foreach (var candidate in selected)
            {
                if (candidate == null) continue;
                candidate.gameObject.SetActive(true);
                candidate.isSelected = true;
            }

            Debug.Log($"[MiniGameSelectionManager] Selected {selected.Count} mini-games: " +
                      $"Skill={GetName(skillCandidate)}, Luck={GetName(luckCandidate)}, Third={GetName(thirdCandidate)}");
        }

        private static MiniGameDescriptor PickRandom(List<MiniGameDescriptor> source, MiniGameCategory category)
        {
            var filtered = source.FindAll(item => item != null && item.category == category);
            return PickRandom(filtered);
        }

        private static MiniGameDescriptor PickRandom(List<MiniGameDescriptor> source)
        {
            if (source == null || source.Count == 0) return null;
            return source[Random.Range(0, source.Count)];
        }

        private static string GetName(MiniGameDescriptor descriptor)
        {
            if (descriptor == null) return "NONE";
            return string.IsNullOrWhiteSpace(descriptor.gameName) ? descriptor.gameObject.name : descriptor.gameName;
        }
    }
}
