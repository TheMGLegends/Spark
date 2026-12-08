using System;
using UnityEngine;
using UnityEngine.Splines;

namespace Spark
{
    public enum WireEnd
    {
        A,
        B
    }

    [RequireComponent(typeof(SplineContainer))]
    [RequireComponent(typeof(SplineExtrude))]
    public class Wire : MonoBehaviour, IHoldable
    {
        [SerializeField, ReadOnly] private Terminal terminalA;
        [SerializeField, ReadOnly] private Terminal terminalB;
        [SerializeField] private CircuitRole wireRole;

        private SplineContainer splineContainer;
        private SplineExtrude splineExtrude;

        public event Action<Wire> OnConnected;
        public event Action<Wire> OnDisconnected;

        public Terminal TerminalA => terminalA;
        public Terminal TerminalB => terminalB;
        public bool IsFullyConnected => terminalA && terminalB;
        public bool IsPartiallyConnected => terminalA || terminalB;
        public CircuitRole WireRole => wireRole;

        public SplineContainer SplineContainer => splineContainer;
        public SplineExtrude SplineExtrude => splineExtrude;
        public GameObject Holder { get; set; }

        private void Awake()
        {
            splineContainer = GetComponent<SplineContainer>();
            splineExtrude = GetComponent<SplineExtrude>();
            splineExtrude.Capped = true;
        }

        private void Start()
        {
            Initialise();
        }

        private void OnDestroy()
        {
            Cleanup();
        }

        private void LateUpdate()
        {
            if (!Holder) { return; }

            Spline spline = splineContainer.Spline;
            int lastIndex = spline.Count - 1;

            BezierKnot holderKnot = spline[lastIndex];
            holderKnot.Position = Holder.transform.position;
            spline.SetKnot(lastIndex, holderKnot);

            splineExtrude.Rebuild();
        }

        public bool Connect(WireEnd wireEnd, Terminal terminal)
        {
            Terminal currentTerminal = GetTerminal(wireEnd);
            Terminal otherTerminal = GetOtherTerminal(wireEnd);
            if (!terminal || currentTerminal || otherTerminal == terminal) { return false; }

            if (terminal.Attach(this))
            {
                SetTerminal(wireEnd, terminal);
                if (IsFullyConnected) { OnConnected?.Invoke(this); }

                return true;
            }

            return false;
        }

        public bool Disconnect(Terminal terminal)
        {
            if (TryGetEnd(terminal, out WireEnd wireEnd))
            {
                return Disconnect(wireEnd);
            }

            return false;
        }

        public bool Disconnect(WireEnd wireEnd)
        {
            Terminal terminal = GetTerminal(wireEnd);
            if (!terminal) { return false; }

            if (terminal.Detach(this))
            {
                bool wasFullyConnected = IsFullyConnected;
                SetTerminal(wireEnd, null);
                if (wasFullyConnected) { OnDisconnected?.Invoke(this); }

                return true;
            }

            return false;
        }

        public bool DisconnectFully()
        {
            bool disconnectedA = Disconnect(WireEnd.A);
            bool disconnectedB = Disconnect(WireEnd.B);

            return disconnectedA && disconnectedB;
        }

        public bool TryGetEnd(Terminal terminal, out WireEnd wireEnd)
        {
            if (terminal)
            {
                if (terminal == terminalA)
                {
                    wireEnd = WireEnd.A;
                    return true;
                }
                else if (terminal == terminalB)
                {
                    wireEnd = WireEnd.B;
                    return true;
                }
            }

            wireEnd = default;
            return false;
        }

        public Terminal GetOtherTerminal(Terminal terminal)
        {
            if (TryGetEnd(terminal, out WireEnd wireEnd))
            {
                return GetOtherTerminal(wireEnd);
            }

            return null;
        }

        public Terminal GetOtherTerminal(WireEnd wireEnd)
        {
            return wireEnd == WireEnd.A ? terminalB : terminalA;
        }

        public Terminal GetTerminal(WireEnd wireEnd)
        {
            return wireEnd == WireEnd.A ? terminalA : terminalB;
        }

        private void SetTerminal(WireEnd wireEnd, Terminal terminal)
        {
            switch (wireEnd)
            {
                case WireEnd.A:
                    terminalA = terminal;
                    break;
                case WireEnd.B:
                    terminalB = terminal;
                    break;
                default:
                    break;
            }
        }

        private void Initialise()
        {
            CircuitSolver.Instance.RegisterWire(this);
        }

        private void Cleanup()
        {
            Disconnect(WireEnd.A);
            Disconnect(WireEnd.B);

            CircuitSolver.Instance.UnregisterWire(this);
        }
    }
}
