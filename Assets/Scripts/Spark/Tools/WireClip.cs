using UnityEngine;
using UnityEngine.Splines;

namespace Spark
{
    public class WireClip : MonoBehaviour, IInteractable, IPlaceable
    {
        [SerializeField, ReadOnly] private Wire attachedWire;
        [SerializeField] private Transform connectionPoint;

        private BezierKnot attachedKnot;

        public Wire AttachedWired => attachedWire;
        public bool IsWireAttached => attachedWire;

        private void OnDestroy()
        {
            if (!IsWireAttached) { return; }

            Spline spline = attachedWire.SplineContainer.Spline;
            if (spline.Remove(attachedKnot))
            {
                attachedWire.SplineExtrude.Rebuild();
                attachedWire = null;
            }
        }

        // TODO: Rethink using splines for wires, too performance intensive when trying to make it look good
        public void OnInteract(Player player)
        {
            if (!player) { return; }

            if (player.TryGetHeldItem(out ObjectRemover remover))
            {
                remover.RemoveObject(gameObject);
            }
            else if (player.TryGetHeldItem(out Wire wire) && !IsWireAttached)
            {
                Vector3 pointPos = connectionPoint.position;
                attachedKnot = new(new Unity.Mathematics.float3(pointPos.x, pointPos.y, pointPos.z));

                Spline spline = wire.SplineContainer.Spline;
                spline.Insert(spline.Count - 1, attachedKnot);
                wire.SplineExtrude.Rebuild();

                attachedWire = wire;
            }
        }
    }
}
