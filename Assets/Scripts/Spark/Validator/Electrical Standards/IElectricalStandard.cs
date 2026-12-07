using System.Collections.Generic;

namespace Spark
{
    public enum ElectricalStandardRule
    {
        WrongWireRole,
        DisconnectedTerminal
    }

    public interface IElectricalStandard
    {
        public List<ValidationIssue> Validate(ValidationContext context);
    }
}
