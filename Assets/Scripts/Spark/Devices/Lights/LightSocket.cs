using UnityEngine;

namespace Spark
{
    [RequireComponent(typeof(BoxCollider))]
    [RequireComponent(typeof(Animator))]
    public class LightSocket : ElectricalDeviceBase, IInteractable, IPlaceable, IHoldable
    {
        [SerializeField, ReadOnly] private Lightbulb connectedLightbulb;
        [SerializeField] private Transform connectionPoint;

        private static readonly int IsAttachingHash = Animator.StringToHash("isAttaching");
        private bool canInteract = true;

        private Animator animator;

        public Lightbulb ConnectedLightbulb => connectedLightbulb;
        public bool IsLightbulbConnected => connectedLightbulb;

        protected override void Awake()
        {
            base.Awake();

            animator = GetComponent<Animator>();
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
                    case Lightbulb lightbulb:
                    {
                        if (canInteract && !connectedLightbulb && lightbulb.Connect(this))
                        {
                            canInteract = false;
                            lightbulb.gameObject.SetActive(false);
                            player.ReleaseHeldItem();
                            animator.SetBool(IsAttachingHash, true);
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
            if (!player || !canInteract || !connectedLightbulb) { return; }

            DestroyLightbulb();
        }

        public void OnPlace(RaycastHit hit, Player player)
        {
            if (!player) { return; }

            Vector3 forward = hit.normal == Vector3.down ? player.transform.forward :
                              hit.normal == Vector3.up ? -player.transform.forward : Vector3.down;
            Vector3 upward = hit.normal;

            player.ReleaseHeldItem();
            transform.SetPositionAndRotation(hit.point, Quaternion.LookRotation(forward, upward));
        }

        public bool Attach(Lightbulb lightbulb)
        {
            if (!lightbulb || IsLightbulbConnected) { return false; }

            connectedLightbulb = lightbulb;
            NotifyInternalConnectivityChanged();
            return true;
        }

        public bool Detach(Lightbulb lightbulb)
        {
            if (!lightbulb || !IsLightbulbConnected || connectedLightbulb != lightbulb) { return false; }

            connectedLightbulb = null;
            NotifyInternalConnectivityChanged();
            return true;
        }

        public bool DisconnectLightbulb()
        {
            if (!IsLightbulbConnected) { return false; }

            return connectedLightbulb.Disconnect(this);
        }

        public override bool CanCurrentPass(Terminal terminalA, Terminal terminalB)
        {
            return IsLightbulbConnected && base.CanCurrentPass(terminalA, terminalB);
        }

        protected override void OnPowerGained()
        {
            if (!connectedLightbulb || !connectedLightbulb.Light) { return; }

            connectedLightbulb.SetActiveState(true);
        }

        protected override void OnPowerLost()
        {
            if (!connectedLightbulb || !connectedLightbulb.Light) { return; }

            connectedLightbulb.SetActiveState(false);
        }

        protected override void Cleanup()
        {
            base.Cleanup();

            DestroyLightbulb();
        }

        private void DestroyLightbulb()
        {
            GameObject lightbulb = connectedLightbulb ? connectedLightbulb.gameObject : null;
            if (DisconnectLightbulb() && lightbulb)
            {
                Destroy(lightbulb);
                canInteract = false;
                animator.SetBool(IsAttachingHash, false);
            }
        }

        private void OnAnim_LightbulbAttached()
        {
            canInteract = true;
            connectedLightbulb.transform.SetPositionAndRotation(connectionPoint.position, connectionPoint.rotation);
            connectedLightbulb.gameObject.SetActive(true);

            if (IsPowered) { connectedLightbulb.SetActiveState(true); }
        }

        private void OnAnim_LightbulbDetached()
        {
            canInteract = true;
        }
    }
}
