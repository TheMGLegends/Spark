using UnityEngine;

namespace Spark
{
    public record ValidationIssue
    {
        public string Key { get; }
        public ElectricalStandardRule Rule { get; }
        public string Message { get; }
        public Transform Target { get; }

        public ValidationIssue(string key, ElectricalStandardRule rule, string message, Transform target)
        {
            Key = key;
            Rule = rule;
            Message = message;
            Target = target;
        }       
    }
}
