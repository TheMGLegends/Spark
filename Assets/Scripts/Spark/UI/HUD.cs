using System.Collections.Generic;
using UnityEngine;

namespace Spark
{
    public class HUD : MonoBehaviour
    {
        [SerializeField] private GameObject itemSlotPrefab;
        [SerializeField] private GameObject buildModeIcon;
        [SerializeField] private GameObject buildHotbar;
        [SerializeField] private GameObject useHotbar;
        [SerializeField] private Color selectedSlotColour = Color.white;
        [SerializeField] private Color unselectedSlotColour = Color.black;

        private readonly List<ItemSlot> buildItemSlots = new();
        private readonly List<ItemSlot> useItemSlots = new();

        private int previouslySelectedBuildSlotIndex;
        private int previouslySelectedUseSlotIndex;

        private Player player;

        private void Start()
        {
            player = FindAnyObjectByType<Player>();
            if (player)
            {
                player.OnHotbarSlotSelected += Player_OnHotbarSlotSelected;
                player.OnBuildModeChanged += Player_OnBuildModeChanged;

                ConstructHotbars();

                bool isBuildModeEnabled = player.IsBuildModeEnabled;
                Player_OnHotbarSlotSelected(isBuildModeEnabled ? player.SelectedPlaceableItemsIndex : player.SelectedUsableItemsIndex, isBuildModeEnabled);
                Player_OnBuildModeChanged(isBuildModeEnabled);
            }
        }

        private void OnDestroy()
        {
            if (player)
            {
                player.OnBuildModeChanged -= Player_OnBuildModeChanged;
                player.OnHotbarSlotSelected -= Player_OnHotbarSlotSelected;
            }
        }

        private void Player_OnHotbarSlotSelected(int selectedItemIndex, bool isBuildModeEnabled)
        {
            ItemSlot previouslySelectedItemSlot;
            ItemSlot currentlySelectedItemSlot;

            if (isBuildModeEnabled)
            {
                if (buildItemSlots.Count == 0) { return; }

                previouslySelectedItemSlot = buildItemSlots[previouslySelectedBuildSlotIndex];
                if (previouslySelectedItemSlot) { previouslySelectedItemSlot.Border.color = unselectedSlotColour; }

                currentlySelectedItemSlot = buildItemSlots[selectedItemIndex];
                if (currentlySelectedItemSlot) { currentlySelectedItemSlot.Border.color = selectedSlotColour; }

                previouslySelectedBuildSlotIndex = selectedItemIndex;
            }
            else
            {
                if (useItemSlots.Count == 0) { return; }

                previouslySelectedItemSlot = useItemSlots[previouslySelectedUseSlotIndex];
                if (previouslySelectedItemSlot) { previouslySelectedItemSlot.Border.color = unselectedSlotColour; }

                currentlySelectedItemSlot = useItemSlots[selectedItemIndex];
                if (currentlySelectedItemSlot) { currentlySelectedItemSlot.Border.color = selectedSlotColour; }

                previouslySelectedUseSlotIndex = selectedItemIndex;
            }

        }

        private void Player_OnBuildModeChanged(bool isBuildModeEnabled)
        {
            buildModeIcon.SetActive(isBuildModeEnabled);

            if (isBuildModeEnabled)
            {
                useHotbar.SetActive(false);
                buildHotbar.SetActive(true);
            }
            else
            {
                buildHotbar.SetActive(false);
                useHotbar.SetActive(true);
            }
        }

        private void ConstructHotbars()
        {
            if (!player) { return; }

            ConstructHotbar(player.PlaceableItems, buildHotbar, buildItemSlots);
            ConstructHotbar(player.UsableItems, useHotbar, useItemSlots);
        }

        private void ConstructHotbar(IReadOnlyList<GameObject> items, GameObject hotbar, List<ItemSlot> itemSlots)
        {
            for (int i = 0; i < items.Count; i++)
            {
                GameObject slot = Instantiate(itemSlotPrefab, hotbar.transform);
                if (slot && slot.TryGetComponent(out ItemSlot itemSlot))
                {
                    itemSlot.SlotNumber.text = (i + 1).ToString();
                    itemSlot.ItemName.text = items[i] ? items[i].name.SplitCamelCase() : "Empty";

                    itemSlots.Add(itemSlot);
                }
            }
        }
    }
}
