using UnityEngine;
using UnityEngine.UI;

namespace Spark
{
    public class IssueMarker : MonoBehaviour
    {
        [SerializeField] private Image issueIcon;
        [SerializeField] private Vector3 offset = new(0f, 0.15f, 0f);

        private string message;

        private Camera camera;

        private void Awake()
        {
            camera = Camera.main;
            gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (!camera) { return; }

            transform.rotation = Quaternion.LookRotation(transform.position - camera.transform.position);
        }

        public void Initialise(ValidationIssue issue, Sprite icon)
        {
            if (issue == null || !issue.Target) { return; }

            message = issue.Message;
            issueIcon.sprite = icon;
            transform.position = issue.Target.position + offset;

            gameObject.SetActive(true);
        }
    }
}
