using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spark
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private Vector3 heldItemOffset = Vector3.zero;
        [SerializeField] private List<GameObject> placeableItems = new();
        [SerializeField] private List<GameObject> usableItems = new();

        private int selectedPlaceableItemsIndex = 0;
        private int selectedUsableItemsIndex = 0;

        private new Camera camera;

        public event Action<int, bool> OnHotbarSlotSelected;
        public event Action<bool> OnBuildModeChanged;

        public bool IsBuildModeEnabled { get; private set; }
        public int SelectedPlaceableItemsIndex => selectedPlaceableItemsIndex;
        public int SelectedUsableItemsIndex => selectedUsableItemsIndex;
        public GameObject HeldItem { get; private set; }
        public GameObject HeldItemType
        {
            get
            {
                List<GameObject> items = IsBuildModeEnabled ? placeableItems : usableItems;
                int index = IsBuildModeEnabled ? selectedPlaceableItemsIndex : selectedUsableItemsIndex;

                return index >= 0 && index < items.Count ? items[index] : null;
            }
        }

        public IReadOnlyList<GameObject> PlaceableItems => placeableItems;
        public IReadOnlyList<GameObject> UsableItems => usableItems;

        private void Start()
        {
            camera = Camera.main;
            SelectHotbarSlot(0);
        }

        public void ToggleBuildMode()
        {
            IsBuildModeEnabled = !IsBuildModeEnabled;
            OnBuildModeChanged?.Invoke(IsBuildModeEnabled);
            SelectHotbarSlot(IsBuildModeEnabled ? selectedPlaceableItemsIndex : selectedUsableItemsIndex);
        }

        public void SelectHotbarSlot(int slotIndex)
        {
            if (HeldItem) { Destroy(HeldItem); }

            if (IsBuildModeEnabled)
            {
                selectedPlaceableItemsIndex = placeableItems.Count > 0 ? Mathf.Clamp(slotIndex, 0, placeableItems.Count - 1) : 0;
                OnHotbarSlotSelected?.Invoke(selectedPlaceableItemsIndex, IsBuildModeEnabled);
            }
            else
            {
                selectedUsableItemsIndex = usableItems.Count > 0 ? Mathf.Clamp(slotIndex, 0, usableItems.Count - 1) : 0;
                OnHotbarSlotSelected?.Invoke(selectedUsableItemsIndex, IsBuildModeEnabled);
            }

            InstantiateHeldItem();
        }

        public void ReleaseHeldItem()
        {
            if (HeldItem) { HeldItem.transform.SetParent(null); }
            HeldItem = null;

            InstantiateHeldItem();
        }

        public bool TryGetHeldItem<T>(out T item)
        {
            if (HeldItem && HeldItem.TryGetComponent(out item))
            {
                return true;
            }

            item = default;
            return false;
        }

        public bool IsHoldingItemType<T>()
        {
            GameObject prefab = HeldItemType;
            return prefab && prefab.TryGetComponent<T>(out _);
        }

        private void InstantiateHeldItem()
        {
            GameObject prefab = HeldItemType;
            if (prefab)
            {
                HeldItem = Instantiate(prefab, camera ? camera.transform : transform);
                if (HeldItem) 
                {
                    HeldItem.transform.SetLocalPositionAndRotation(heldItemOffset, Quaternion.LookRotation(-Vector3.forward));
                }
            }
        }
    }
}
