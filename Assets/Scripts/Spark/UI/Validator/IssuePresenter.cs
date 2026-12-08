using System.Collections.Generic;
using UnityEngine;

namespace Spark
{
    public class IssuePresenter : MonoBehaviour
    {
        [SerializeField] private Dictionary<ElectricalStandardRule, Sprite> issueIcons;
        [SerializeField] private GameObject issueMarkerPrefab;

        private readonly Dictionary<string, IssueMarker> activeMarkers = new();

        private ValidationRunner validationRunner;

        private void Awake()
        {
            validationRunner = FindAnyObjectByType<ValidationRunner>();
            if (!validationRunner)
            {
                Message.LogError($"An {typeof(IssuePresenter).Name} is in the scene, therefore a {typeof(ValidationRunner).Name} is required to be in the scene as well.");
            }
        }

        private void OnDestroy()
        {
            foreach (IssueMarker marker in activeMarkers.Values)
            {
                if (marker) { Destroy(marker.gameObject); }
            }

            activeMarkers.Clear();
        }

        private void OnEnable()
        {
            if (validationRunner)
            {
                validationRunner.OnValidationCompleted += UpdateMarkers;
            }
        }

        private void OnDisable()
        {
            if (validationRunner)
            {
                validationRunner.OnValidationCompleted -= UpdateMarkers;
            }
        }

        private void UpdateMarkers(IReadOnlyList<ValidationIssue> issues)
        {
            if (!issueMarkerPrefab) { return; }

            HashSet<string> currentKeys = new();
            foreach (ValidationIssue issue in issues)
            {
                if (issue == null || !issue.Target) { continue; }

                currentKeys.Add(issue.Key);

                if (activeMarkers.TryGetValue(issue.Key, out IssueMarker marker))
                {
                    if (marker) { continue; }
                    activeMarkers.Remove(issue.Key);
                }

                GameObject go = Instantiate(issueMarkerPrefab);
                if (go && go.TryGetComponent(out IssueMarker newMarker))
                {
                    newMarker.Initialise(issue, issueIcons[issue.Rule]);
                    activeMarkers.Add(issue.Key, newMarker);
                }
            }

            List<string> resolvedKeys = new();
            foreach (KeyValuePair<string, IssueMarker> pair in activeMarkers)
            {
                if (!currentKeys.Contains(pair.Key))
                {
                    if (pair.Value) { Destroy(pair.Value.gameObject); }
                    resolvedKeys.Add(pair.Key);
                }
            }

            foreach (string key in resolvedKeys)
            {
                activeMarkers.Remove(key);
            }
        }
    }
}
