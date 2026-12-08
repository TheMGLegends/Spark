using UnityEngine;
using UnityEngine.Splines;

namespace Spark
{
    [RequireComponent(typeof(BoxCollider))]
    public class Terminal : MonoBehaviour, IInteractable
    {
        [SerializeField, DisplayName("Owner"), ReadOnly] private GameObject owningObject;
        [SerializeField, ReadOnly] private Wire connectedWire;
        [SerializeField] private CircuitRole terminalRole;
        [SerializeField] private Transform connectionPoint;

        private IElectricalDevice owner;

        public IElectricalDevice Owner => owner;
        public Wire ConnectedWire => connectedWire;
        public bool IsWireConnected => connectedWire;
        public CircuitRole TerminalRole => terminalRole;
        public Transform ConnectionPoint => connectionPoint.transform;

        private void Awake()
        {
            SetOwner();
        }

        private void OnDestroy()
        {
            Cleanup();
        }

        public void OnInteract(Player player)
        {
            if (!player) { return; }

            if (player.TryGetHeldItem(out IHoldable heldItem))
            {
                switch (heldItem)
                {
                    case ObjectRemover remover:
                        remover.RemoveObject(owningObject);
                        break;
                    case Multimeter multimeter:
                        multimeter.TryProbeTerminal(this);
                        break;
                    case Wire wire:
                    {
                        if (IsWireConnected) { break; }

                        Vector3 pointPos = connectionPoint.position;
                        BezierKnot terminalKnot = new(new Unity.Mathematics.float3(pointPos.x, pointPos.y, pointPos.z));

                        Spline spline = wire.SplineContainer.Spline;
                        if (!wire.IsPartiallyConnected && wire.Connect(WireEnd.A, this))
                        {
                            wire.Holder = player.gameObject;
                            wire.transform.SetParent(null);
                            wire.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

                            Vector3 playerPos = player.transform.position;
                            BezierKnot playerKnot = new(new Unity.Mathematics.float3(playerPos.x, playerPos.y, playerPos.z));

                            spline.Add(terminalKnot);
                            spline.Add(playerKnot);
                        }
                        else if (wire.IsPartiallyConnected && wire.Connect(WireEnd.B, this))
                        {
                            spline.SetKnot(spline.Count - 1, terminalKnot);
                            wire.SplineExtrude.Rebuild();

                            wire.Holder = null;
                            player.ReleaseHeldItem();
                        }

                        break;
                    }
                    default:
                        break;
                }
            }
        }

        public void OnSecondaryInteract(Player player)
        {
            if (!player || !IsWireConnected) { return; }

            DestroyWire();
        }

        public bool Attach(Wire wire)
        {
            if (!wire || IsWireConnected) { return false; }

            connectedWire = wire;
            return true;
        }

        public bool Detach(Wire wire)
        {
            if (!wire || !IsWireConnected || connectedWire != wire) { return false; }

            connectedWire = null;
            return true;
        }

        public bool DisconnectWire()
        {
            if (!IsWireConnected) { return false; }

            return connectedWire.Disconnect(this);
        }

        private void SetOwner()
        {
            IElectricalDevice electricalDevice = GetComponentInParent<IElectricalDevice>();
            if (electricalDevice != null)
            {
                owner = electricalDevice;

                MonoBehaviour mono = electricalDevice as MonoBehaviour;
                if (mono) { owningObject = mono.gameObject; }
            }
        }

        private void Cleanup()
        {
            DestroyWire();
        }

        private void DestroyWire()
        {
            GameObject wireObject = connectedWire ? connectedWire.gameObject : null;
            if (DisconnectWire() && wireObject)
            {
                Destroy(wireObject);
            }
        }
    }
}
