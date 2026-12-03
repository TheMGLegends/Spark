using UnityEngine;

namespace Spark
{
    [RequireComponent(typeof(Light))]
    public class Lightbulb : MonoBehaviour
    {
        [SerializeField, ReadOnly] private LightSocket connectedLightSocket;

        private new Light light;
        private MeshRenderer meshRenderer;

        public LightSocket ConnectedLightSocket => connectedLightSocket;
        public bool IsLightSocketConnected => connectedLightSocket;
        public Light Light => light;

        private void Awake()
        {
            light = GetComponent<Light>();
            meshRenderer = GetComponentInChildren<MeshRenderer>();

            DeactivateLight();
        }

        public bool Connect(LightSocket lightSocket)
        {
            if (!lightSocket || IsLightSocketConnected) { return false; }

            if (lightSocket.Attach(this))
            {
                connectedLightSocket = lightSocket;
                return true;
            }

            return false;
        }

        public bool Disconnect(LightSocket lightSocket)
        {
            if (!lightSocket || !IsLightSocketConnected || connectedLightSocket != lightSocket) { return false; }

            if (lightSocket.Detach(this))
            {
                gameObject.SetActive(false);
                connectedLightSocket = null;
                return true;
            }

            return false;
        }

        public void ActivateLight()
        {
            if (!light || !meshRenderer) { return; }

            light.enabled = true;
            meshRenderer.material.EnableKeyword("_EMISSION");
        }

        public void DeactivateLight()
        {
            if (!light || !meshRenderer) { return; }

            light.enabled = false;
            meshRenderer.material.DisableKeyword("_EMISSION");
        }
    }
}
