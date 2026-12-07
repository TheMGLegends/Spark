using System.Collections.Generic;
using UnityEngine;

namespace Spark
{
    public class CircuitSolver : MonoBehaviour
    {
        [SerializeField, ReadOnly] private List<Object> devices = new();
        [SerializeField, ReadOnly] private List<Wire> wires = new();
        [SerializeField, ReadOnly] private bool isDirty = true;

        private readonly List<IElectricalDevice> electricalDevices = new();

        public static CircuitSolver Instance { get; private set; }

        public IReadOnlyList<IElectricalDevice> ElectricalDevices => electricalDevices;
        public IReadOnlyList<Wire> Wires => wires;

        public event System.Action OnCircuitChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
            }
            else
            {
                Instance = this;
            }
        }

        private void LateUpdate()
        {
            if (!isDirty) { return; }

            EvaluateCircuits();
        }

        public bool RegisterElectricalDevice(IElectricalDevice electricalDevice)
        {
            if (electricalDevice == null || electricalDevices.Contains(electricalDevice)) { return false; }

            MarkDirty();
            electricalDevice.OnInternalConnectivityChanged += ElectricalDevice_EventRaised;
            electricalDevices.Add(electricalDevice);

#if UNITY_EDITOR
            Object device = electricalDevice as Object;
            if (device) { devices.Add(device); }
#endif

            return true;
        }

        public bool UnregisterElectricalDevice(IElectricalDevice electricalDevice)
        {
            if (electricalDevice == null || !electricalDevices.Contains(electricalDevice)) { return false; }

            MarkDirty();
            electricalDevice.OnInternalConnectivityChanged -= ElectricalDevice_EventRaised;

#if UNITY_EDITOR
            Object device = electricalDevice as Object;
            if (device) { devices.Remove(device); }
#endif

            return electricalDevices.Remove(electricalDevice);
        }

        public bool RegisterWire(Wire wire)
        {
            if (wire == null || wires.Contains(wire)) { return false; }

            MarkDirty();
            wire.OnConnected += Wire_EventRaised;
            wire.OnDisconnected += Wire_EventRaised;
            wires.Add(wire);

            return true;
        }

        public bool UnregisterWire(Wire wire)
        {
            if (wire == null || !wires.Contains(wire)) { return false; }

            MarkDirty();
            wire.OnDisconnected -= Wire_EventRaised;
            wire.OnConnected -= Wire_EventRaised;
            return wires.Remove(wire);
        }

        public bool AreTerminalsConnected(Terminal terminalA, Terminal terminalB)
        {
            if (!terminalA || !terminalB || terminalA == terminalB) { return false; }

            HashSet<Terminal> visited = new() { terminalA };
            Stack<Terminal> pending = new();
            pending.Push(terminalA);

            while (pending.Count > 0)
            {
                Terminal current = pending.Pop();
                if (current == terminalB) { return true; }

                Wire wire = current.ConnectedWire;
                if (wire)
                {
                    Terminal across = wire.GetOtherTerminal(current);
                    if (across && visited.Add(across)) { pending.Push(across); }
                }

                IElectricalDevice device = current.Owner;
                if (device == null) { continue; }

                foreach (Terminal other in device.Terminals)
                {
                    if (other != current && device.CanCurrentPass(current, other) && visited.Add(other))
                    {
                        pending.Push(other);
                    }
                }
            }

            return false;
        }

        private void EvaluateCircuits()
        {
            isDirty = false;

            foreach (IElectricalDevice electricalDevice in electricalDevices)
            {
                if (electricalDevice is IPowerSource powerSourceDevice)
                {
                    HashSet<IElectricalDevice> positiveTerminalVisitedDevices = TraverseTerminal(powerSourceDevice.PositiveTerminal);
                    HashSet<IElectricalDevice> negativeTerminalVisitedDevices = TraverseTerminal(powerSourceDevice.NegativeTerminal);

                    foreach (IElectricalDevice visitedDevice in positiveTerminalVisitedDevices)
                    {
                        bool powered = negativeTerminalVisitedDevices.Contains(visitedDevice);
                        visitedDevice.SetPowered(powered);
                    }

                    foreach (IElectricalDevice visitedDevice in negativeTerminalVisitedDevices)
                    {
                        bool powered = positiveTerminalVisitedDevices.Contains(visitedDevice);
                        visitedDevice.SetPowered(powered);
                    }
                }
            }
        }

        private HashSet<IElectricalDevice> TraverseTerminal(Terminal startingTerminal)
        {
            if (!startingTerminal) { return new HashSet<IElectricalDevice>(); }

            HashSet<IElectricalDevice> reachedDevices = new();
            HashSet<Terminal> visitedTerminals = new();
            Stack<Terminal> pendingTerminals = new();
            pendingTerminals.Push(startingTerminal);

            while (pendingTerminals.Count > 0)
            {
                Terminal leavingTerminal = pendingTerminals.Pop();

                Wire wire = leavingTerminal.ConnectedWire;
                if (!wire) { continue; }

                Terminal arrivedTerminal = wire.GetOtherTerminal(leavingTerminal);
                if (!arrivedTerminal || !visitedTerminals.Add(arrivedTerminal)) { continue; }

                IElectricalDevice electricalDevice = arrivedTerminal.Owner;
                if (electricalDevice == null)
                {
                    Message.LogError($"{arrivedTerminal.name} is a {typeof(Terminal).Name}, but it's not associated with a {typeof(IElectricalDevice).Name}, make sure it's attached to a valid device.");
                    continue;
                }

                bool canPassThrough = false;
                foreach (Terminal otherTerminal in electricalDevice.Terminals)
                {
                    if (otherTerminal != arrivedTerminal && electricalDevice.CanCurrentPass(arrivedTerminal, otherTerminal))
                    {
                        canPassThrough = true;
                        pendingTerminals.Push(otherTerminal);
                    }
                }

                if (canPassThrough) { reachedDevices.Add(electricalDevice); }
            }

            return reachedDevices;
        }

        private void ElectricalDevice_EventRaised(IElectricalDevice electricalDevice) => MarkDirty();

        private void Wire_EventRaised(Wire wire) => MarkDirty();

        private void MarkDirty()
        {
            isDirty = true;
            OnCircuitChanged?.Invoke();
        }
    }
}
