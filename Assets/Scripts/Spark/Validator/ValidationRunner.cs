using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spark
{
    [RequireComponent(typeof(BoxCollider))]
    [RequireComponent(typeof(Animator))]
    public class ValidationRunner : MonoBehaviour, IInteractable
    {
        [SerializeField] private AudioClip buttonPress;

        private static readonly int OnPressHash = Animator.StringToHash("onPress");
        private IElectricalStandard activeStandard;
        private List<ValidationIssue> issues = new();

        private Animator animator;

        public event Action<IReadOnlyList<ValidationIssue>> OnValidationCompleted;

        public IReadOnlyList<ValidationIssue> Issues => issues;

        private void Awake()
        {
            activeStandard = new UKElectricalStandard();
            animator = GetComponent<Animator>();
        }

        public void Validate()
        {
            CircuitSolver solver = CircuitSolver.Instance;
            ValidationContext context = new(solver.ElectricalDevices, solver.Wires);
            issues = activeStandard.Validate(context);

            OnValidationCompleted?.Invoke(issues);
        }

        public void OnInteract(Player player)
        {
            if (!player) { return; }

            AudioSource.PlayClipAtPoint(buttonPress, transform.position);
            animator.SetTrigger(OnPressHash);
            Validate();
        }
    }
}
