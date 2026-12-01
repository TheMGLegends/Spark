using UnityEngine;
using UnityEngine.Splines;

namespace Spark
{
    public class WireClip : MonoBehaviour, IInteractable, IPlaceable
    {
        [SerializeField, ReadOnly] private Wire attachedWire;
        [SerializeField] private Transform connectionPoint;

        public Wire AttachedWired => attachedWire;
        public bool IsWireAttached => attachedWire;

        // TODO: Rethink using splines for wires, too performance intensive when trying to make it look good

        public void OnInteract(Player player)
        {
            if (!player || IsWireAttached) { return; }

            if (player.TryGetHeldItem(out Wire wire))
            {
                Vector3 pointPos = connectionPoint.position;
                BezierKnot clipKnot = new(new Unity.Mathematics.float3(pointPos.x, pointPos.y, pointPos.z));

                Spline spline = wire.SplineContainer.Spline;
                spline.Insert(spline.Count - 1, clipKnot);
                wire.SplineExtrude.Rebuild();

                attachedWire = wire;
            }
        }
    }
}
