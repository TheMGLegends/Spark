using System.Collections.Generic;

namespace Spark
{
    public record ValidationContext
    {
        public IReadOnlyList<IElectricalDevice> ElectricalDevices { get; }
        public IReadOnlyList<Wire> Wires { get; }

        public ValidationContext(IReadOnlyList<IElectricalDevice> electricalDevices, IReadOnlyList<Wire> wires)
        {
            ElectricalDevices = electricalDevices;
            Wires = wires;
        }
    }
}
