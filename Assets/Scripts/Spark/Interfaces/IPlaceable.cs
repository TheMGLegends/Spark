using UnityEngine;

namespace Spark
{
    public interface IPlaceable
    {
        Transform transform { get; }

        public void OnPlace(RaycastHit hit, Player player)
        {
            if (!player || !transform) { return; }

            Vector3 forward = hit.normal;
            Vector3 upward = hit.normal == Vector3.up ? player.transform.forward :
                             hit.normal == Vector3.down ? -player.transform.forward : Vector3.up;

            player.ReleaseHeldItem();
            transform.SetPositionAndRotation(hit.point, Quaternion.LookRotation(forward, upward));
        }
    }
}
