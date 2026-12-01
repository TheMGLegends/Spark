using UnityEngine;

namespace Spark
{
    public interface IPlaceable
    {
#pragma warning disable IDE1006 // Naming Styles
        Transform transform { get; }
#pragma warning restore IDE1006 // Naming Styles

        public void OnPlace(RaycastHit hit, Player player)
        {
            if (!transform || !player) { return; }

            Vector3 forward = hit.normal;
            Vector3 upward = hit.normal == Vector3.up ? player.transform.forward :
                             hit.normal == Vector3.down ? -player.transform.forward : Vector3.up;

            player.ReleaseHeldItem();
            transform.SetPositionAndRotation(hit.point, Quaternion.LookRotation(forward, upward));
        }
    }
}
