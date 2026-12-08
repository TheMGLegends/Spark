using UnityEngine;

namespace Spark
{
    public class ObjectRemover : MonoBehaviour, IHoldable
    {
        public void RemoveObject(GameObject gameObject)
        {
            if (!gameObject) { return; }

            Destroy(gameObject);
        }
    }
}
