using UnityEngine;

namespace Spark
{
    [RequireComponent(typeof(BoxCollider))]
    [RequireComponent(typeof(Animator))]
    public class Switch : ElectricalDeviceBase, IInteractable, IPlaceable, IHoldable
    {
        [SerializeField, ReadOnly] private bool isClosed;
        [SerializeField] private AudioClip switchClick;

        private static readonly int IsSwitchingHash = Animator.StringToHash("isSwitching");

        private Animator animator;

        public bool IsClosed => isClosed;

        protected override void Awake()
        {
            base.Awake();

            animator = GetComponent<Animator>();
        }

        public void OnInteract(Player player)
        {
            if (!player) { return; }

            if (player.TryGetHeldItem(out ObjectRemover remover))
            {
                remover.RemoveObject(gameObject);
            }
            else
            {
                AudioSource.PlayClipAtPoint(switchClick, transform.position);
                animator.SetTrigger(IsSwitchingHash);
                isClosed = !isClosed;
                NotifyInternalConnectivityChanged();
            }
        }

        public override bool CanCurrentPass(Terminal terminalA, Terminal terminalB)
        {
            return IsClosed && terminalA != terminalB &&
                   terminals.Contains(terminalA) && terminals.Contains(terminalB) &&
                   terminalA.TerminalRole == CircuitRole.Live && terminalB.TerminalRole == CircuitRole.Live;
        }
    }
}
