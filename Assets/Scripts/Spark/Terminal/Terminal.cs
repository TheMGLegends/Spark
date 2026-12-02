using UnityEngine;
using UnityEngine.Splines;

namespace Spark
{
    [RequireComponent(typeof(BoxCollider))]
    public class Terminal : MonoBehaviour, IInteractable
    {
        [SerializeField, DisplayName("Owner"), ReadOnly] private MonoBehaviour owningDevice;
        [SerializeField, ReadOnly] private Wire connectedWire;
        [SerializeField] private CircuitRole terminalType;
        [SerializeField] private Transform connectionPoint;

        private IElectricalDevice owner;

        public IElectricalDevice Owner => owner;
        public Wire ConnectedWire => connectedWire;
        public bool IsWireConnected => connectedWire;
        public CircuitRole TerminalType => terminalType;

        private void Awake()
        {
            SetOwner();
            SetConnectionPoint();
        }

        private void OnDestroy()
        {
            Cleanup();
        }

        public void OnInteract(Player player)
        {
            if (!player) { return; }

            if (player.TryGetHeldItem(out Multimeter multimeter))
            {
                multimeter.TryProbeTerminal(this);
            }
            else if (!IsWireConnected && player.TryGetHeldItem(out Wire wire))
            {
                Vector3 pointPos = connectionPoint.position;
                BezierKnot terminalKnot = new(new Unity.Mathematics.float3(pointPos.x, pointPos.y, pointPos.z));

                Spline spline = wire.SplineContainer.Spline;
                if (wire.IsPartiallyConnected && wire.Connect(WireEnd.B, this))
                {
                    spline.SetKnot(spline.Count - 1, terminalKnot);
                    wire.SplineExtrude.Rebuild();

                    wire.Holder = null;
                    player.ReleaseHeldItem();
                }
                else if (!wire.IsPartiallyConnected && wire.Connect(WireEnd.A, this))
                {
                    wire.Holder = player;
                    wire.transform.SetParent(null);
                    wire.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

                    Vector3 playerPos = player.transform.position;
                    BezierKnot playerKnot = new(new Unity.Mathematics.float3(playerPos.x, playerPos.y, playerPos.z));

                    spline.Add(terminalKnot);
                    spline.Add(playerKnot);
                }
            }
        }

        public void OnSecondaryInteract(Player player)
        {
            if (!player || !IsWireConnected) { return; }

            Destroy(connectedWire.gameObject);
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
                owningDevice = electricalDevice as MonoBehaviour;
                owner = electricalDevice;
            }
            else
            {
                Message.LogError($"{gameObject.name} is a {typeof(Terminal).Name}, therefore it needs to be attached to a parent MonoBehaviour object that implements the {typeof(IElectricalDevice).Name} interface.");
            }
        }

        private void SetConnectionPoint()
        {
            if (!owningDevice) { return; }

            if (!connectionPoint)
            {
                connectionPoint = owningDevice.transform;
                Message.LogWarning($"{gameObject.name}'s connectionPoint was not set in the editor, defaulting to {owningDevice.name}'s transform as the connectionPoint.");
            }
        }

        private void Cleanup()
        {
            GameObject wireObject = connectedWire ? connectedWire.gameObject : null;
            if (DisconnectWire() && wireObject)
            {
                Destroy(wireObject);
            }
        }
    }
}
