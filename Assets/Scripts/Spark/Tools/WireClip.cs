using UnityEngine;
using UnityEngine.Splines;

namespace Spark
{
    public class WireClip : MonoBehaviour, IInteractable, IPlaceable, IHoldable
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

        public void OnInteract(Player player)
        {
            if (!player) { return; }

            if (player.TryGetHeldItem(out IHoldable heldItem))
            {
                switch (heldItem)
                {
                    case ObjectRemover remover:
                        remover.RemoveObject(gameObject);
                        break;
                    case Wire wire:
                    {
                        if (!IsWireAttached)
                        {
                            Vector3 pointPos = connectionPoint.position;
                            attachedKnot = new(new Unity.Mathematics.float3(pointPos.x, pointPos.y, pointPos.z));

                            Spline spline = wire.SplineContainer.Spline;
                            spline.Insert(spline.Count - 1, attachedKnot);
                            wire.SplineExtrude.Rebuild();

                            attachedWire = wire;
                        }

                        break;
                    }
                    default:
                        break;
                }
            }
        }
    }
}
