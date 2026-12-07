using System.Collections.Generic;
using Unity.GraphToolkit.Editor;

namespace Spark
{
    public class UKElectricalStandard : IElectricalStandard
    {
        public List<ValidationIssue> Validate(ValidationContext context)
        {
            List<ValidationIssue> issues = new();

            // INFO: Wrong Wire Role Check
            foreach (Wire wire in context.Wires)
            {
                if (!wire) { continue; }

                ValidateWireEnd(wire, WireEnd.A, issues);
                ValidateWireEnd(wire, WireEnd.B, issues);
            }

            // INFO: Disconnected Terminal Check
            foreach (IElectricalDevice electricalDevice in context.ElectricalDevices)
            {
                if (electricalDevice == null) { continue; }

                ValidateTerminals(electricalDevice.Terminals, issues);
            }

            return issues;
        }
        
        private void ValidateWireEnd(Wire wire, WireEnd wireEnd, List<ValidationIssue> issues)
        {
            Terminal terminal = wire.GetTerminal(wireEnd);
            if (!terminal) { return; }

            CircuitRole terminalRole = terminal.TerminalRole;
            CircuitRole wireRole = wire.WireRole;

            if (AcceptsWire(terminalRole, wireRole)) { return; }

            string key = $"{nameof(ElectricalStandardRule.WrongWireRole)}:{terminal.GetEntityId()}";
            string message = $"{wire.WireRole} wire connected to a {terminal.TerminalRole} terminal.";

            issues.Add(new ValidationIssue(
                key,
                ElectricalStandardRule.WrongWireRole,
                message,
                terminal.ConnectionPoint.transform
            ));
        }

        private bool AcceptsWire(CircuitRole terminalRole, CircuitRole wireRole)
        {
            return terminalRole == wireRole;
        }

        private void ValidateTerminals(IReadOnlyList<Terminal> terminals, List<ValidationIssue> issues)
        {
            foreach (Terminal terminal in terminals)
            {
                if (!terminal || terminal.IsWireConnected) { continue;  }

                string key = $"{nameof(ElectricalStandardRule.DisconnectedTerminal)}:{terminal.GetEntityId()}";
                string message = $"There is no {terminal.TerminalRole} wire connected to the {terminal.TerminalRole} terminal.";

                issues.Add(new ValidationIssue(
                    key,
                    ElectricalStandardRule.DisconnectedTerminal,
                    message,
                    terminal.ConnectionPoint.transform
                ));
            }
        }
    }
}
