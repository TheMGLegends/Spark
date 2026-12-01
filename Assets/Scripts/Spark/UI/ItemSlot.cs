using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Spark
{
    public class ItemSlot : MonoBehaviour
    {
        [SerializeField] private Image border;
        [SerializeField] private TextMeshProUGUI slotNumber;
        [SerializeField] private TextMeshProUGUI itemName;

        public Image Border => border;
        public TextMeshProUGUI SlotNumber => slotNumber;
        public TextMeshProUGUI ItemName => itemName;
    }
}
