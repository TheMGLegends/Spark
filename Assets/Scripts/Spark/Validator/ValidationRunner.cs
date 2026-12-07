using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spark
{
    [RequireComponent(typeof(BoxCollider))]
    public class ValidationRunner : MonoBehaviour, IInteractable
    {
        private IElectricalStandard activeStandard;
        private List<ValidationIssue> issues = new();

        public IReadOnlyList<ValidationIssue> Issues => issues;

        public event Action<IReadOnlyList<ValidationIssue>> OnValidationCompleted;

        private void Awake()
        {
            activeStandard = new UKElectricalStandard();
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

            Validate();
        }
    }
}
