using UnityEngine;

namespace Spark
{
    [RequireComponent(typeof(BoxCollider))]
    [RequireComponent(typeof(Animator))]
    public class LightSocket : ElectricalDeviceBase, IInteractable, IPlaceable
    {
        [SerializeField, ReadOnly] private Lightbulb connectedLightbulb;
        [SerializeField] private Transform connectionPoint;

        private Animator animator;
        private bool canInteract = true;
        private static readonly int IsAttachingHash = Animator.StringToHash("isAttaching");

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

            if (player.TryGetHeldItem(out ObjectRemover remover))
            {
                remover.RemoveObject(gameObject);
            }
            else if (player.TryGetHeldItem(out Lightbulb lightbulb) && canInteract && !connectedLightbulb)
            {
                if (lightbulb.Connect(this))
                {
                    canInteract = false;
                    lightbulb.gameObject.SetActive(false);
                    player.ReleaseHeldItem();
                    animator.SetBool(IsAttachingHash, true);
                }
            }
        }

        public void OnSecondaryInteract(Player player)
        {
            if (!player || !canInteract || !connectedLightbulb) { return; }

            GameObject lightbulb = connectedLightbulb.gameObject;
            if (connectedLightbulb.Disconnect(this))
            {
                Destroy(lightbulb);
                canInteract = false;
                animator.SetBool(IsAttachingHash, false);
            }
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

            connectedLightbulb.ActivateLight();
        }

        protected override void OnPowerLost()
        {
            if (!connectedLightbulb || !connectedLightbulb.Light) { return; }

            connectedLightbulb.DeactivateLight();
        }

        protected override void Cleanup()
        {
            base.Cleanup();

            GameObject lightbulbObject = connectedLightbulb ? connectedLightbulb.gameObject : null;
            if (DisconnectLightbulb() && lightbulbObject)
            {
                Destroy(lightbulbObject);
            }
        }

        private void OnAnim_LightbulbAttached()
        {
            canInteract = true;
            connectedLightbulb.transform.SetPositionAndRotation(connectionPoint.position, connectionPoint.rotation);
            connectedLightbulb.gameObject.SetActive(true);

            if (IsPowered)
            {
                connectedLightbulb.ActivateLight();
            }
        }

        private void OnAnim_LightbulbDetached()
        {
            canInteract = true;
        }
    }
}
