using UnityEngine;

namespace Spark
{
    public class ObjectRemover : MonoBehaviour
    {
        public void RemoveObject(GameObject gameObject)
        {
            if (!gameObject) { return; }

            Destroy(gameObject);
        }
    }
}
