using UnityEngine;

namespace Spark
{
    public class Battery : ElectricalDeviceBase, IPowerSource, IInteractable, IPlaceable, IHoldable
    {
        [SerializeField] private Terminal positiveTerminal;
        [SerializeField] private Terminal negativeTerminal;

        public Terminal PositiveTerminal => positiveTerminal;
        public Terminal NegativeTerminal => negativeTerminal;

        public void OnInteract(Player player)
        {
            if (!player) { return; }

            if (player.TryGetHeldItem(out ObjectRemover remover))
            {
                remover.RemoveObject(gameObject);
            }
        }

        public void OnPlace(RaycastHit hit, Player player)
        {
            if (!player || hit.normal != Vector3.up) { return; }

            Vector3 forward = -player.transform.forward;
            Vector3 upward = hit.normal;

            player.ReleaseHeldItem();
            transform.SetPositionAndRotation(hit.point, Quaternion.LookRotation(forward, upward));
        }

        public override bool CanCurrentPass(Terminal terminalA, Terminal terminalB)
        {
            return false;
        }
    }
}
