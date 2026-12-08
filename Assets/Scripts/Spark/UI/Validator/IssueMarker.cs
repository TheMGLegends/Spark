using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UI;

namespace Spark
{
    [RequireComponent(typeof(LookAtConstraint))]
    public class IssueMarker : MonoBehaviour
    {
        [SerializeField] private Image issueIcon;
        [SerializeField] private Vector3 offset = new(0f, 0.15f, 0f);

        private string message;

        private LookAtConstraint lookAtConstraint;

        private void Awake()
        {
            lookAtConstraint = GetComponent<LookAtConstraint>();

            Camera camera = Camera.main;
            if (camera)
            {
                ConstraintSource source = new()
                {
                    sourceTransform = camera.transform,
                    weight = 1
                };

                lookAtConstraint.AddSource(source);
            }

            gameObject.SetActive(false);
        }

        public void Initialise(ValidationIssue issue, Sprite icon)
        {
            if (issue == null || !issue.Target) { return; }

            message = issue.Message;
            issueIcon.sprite = icon;
            transform.position = issue.Target.position + offset;

            gameObject.SetActive(true);
            lookAtConstraint.constraintActive = true;
        }
    }
}
