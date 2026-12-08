using UnityEngine;
using UnityEngine.InputSystem;

namespace Spark
{
    [RequireComponent(typeof(Player))]
    public abstract class BaseController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField, Min(0.1f)] protected float movementSpeed = 2.0f;

        [Header("Interaction Settings")]
        [SerializeField] private LayerMask interactableMask;
        [SerializeField, Min(0.1f)] private float interactionDistance = 10.0f;

        [Header("Placement Settings")]
        [SerializeField] private LayerMask placeableMask;
        [SerializeField, Min(0.1f)] private float placementDistance = 10.0f;

        protected Player player;
        protected Camera camera;

        protected virtual void Awake()
        {
            player = GetComponent<Player>();
            camera = Camera.main;
        }

        protected void OnInteract(InputAction.CallbackContext context)
        {
            if (!player || player.IsBuildModeEnabled) { return; }

            if (TryGetInteractable(out IInteractable interactable))
            {
                interactable.OnInteract(player);
                return;
            }
        }

        protected void OnSecondaryInteract(InputAction.CallbackContext context)
        {
            if (!player || player.IsBuildModeEnabled) { return; }

            if (TryGetInteractable(out IInteractable interactable))
            {
                interactable.OnSecondaryInteract(player);
            }
        }

        protected void OnPlace(InputAction.CallbackContext context)
        {
            if (!player || !player.IsBuildModeEnabled) { return; }

            if (TryGetPlaceable(out IPlaceable placeable, out RaycastHit hit))
            {
                placeable.OnPlace(hit, player);
            }
        }

        protected void OnToggleBuildMode(InputAction.CallbackContext context)
        {
            if (!player) { return; }

            player.ToggleBuildMode();
        }

        protected void OnHotbarSelect(InputAction.CallbackContext context)
        {
            if (!player) { return; }

            int slotIndex = Mathf.RoundToInt(context.ReadValue<float>());
            player.SelectHotbarSlot(slotIndex);
        }

        private bool TryGetInteractable(out IInteractable interactable)
        {
            interactable = null;

            if (TryGetHit(interactionDistance, interactableMask, out RaycastHit hit))
            {
                hit.collider.TryGetComponent(out interactable);
            }

            return interactable != null;
        }

        private bool TryGetPlaceable(out IPlaceable placeable, out RaycastHit hit)
        {
            placeable = null;
            hit = default;

            if (TryGetHit(placementDistance, placeableMask, out hit))
            {
                player.TryGetHeldItem(out placeable);
            }

            return placeable != null;
        }

        private bool TryGetHit(float maxDistance, LayerMask layerMask, out RaycastHit hit)
        {
            hit = default;

            if (!camera || Pointer.current == null) { return false; }

            Ray ray = camera.ScreenPointToRay(Pointer.current.position.ReadValue());
            return Physics.Raycast(ray, out hit, maxDistance, layerMask);
        }
    }
}
