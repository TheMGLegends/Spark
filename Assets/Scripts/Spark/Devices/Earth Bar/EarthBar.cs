using UnityEngine;

namespace Spark
{
    public class EarthBar : MonoBehaviour, IInteractable, IPlaceable, IHoldable
    {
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
            if (!player) { return; }

            Vector3 forward = hit.normal == Vector3.up ? -player.transform.forward :
                              hit.normal == Vector3.down ? player.transform.forward : Vector3.down;
            Vector3 upward = hit.normal;

            player.ReleaseHeldItem();
            transform.SetPositionAndRotation(hit.point, Quaternion.LookRotation(forward, upward));
        }
    }
}
