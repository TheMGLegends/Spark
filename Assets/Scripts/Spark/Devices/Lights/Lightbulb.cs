using UnityEngine;

namespace Spark
{
    [RequireComponent(typeof(Light))]
    public class Lightbulb : MonoBehaviour, IHoldable
    {
        [SerializeField, ReadOnly] private LightSocket connectedLightSocket;
        [SerializeField] private Material glowMaterial;
        [SerializeField] private Material noGlowMaterial;

        private bool isActive;

        private Light light;
        private MeshRenderer meshRenderer;

        public LightSocket ConnectedLightSocket => connectedLightSocket;
        public bool IsLightSocketConnected => connectedLightSocket;
        public Light Light => light;

        private void Awake()
        {
            light = GetComponent<Light>();
            meshRenderer = GetComponentInChildren<MeshRenderer>();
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

        public void SetActiveState(bool active)
        {
            if (!light || !meshRenderer || isActive == active) { return; }

            isActive = active;
            light.enabled = isActive;
            meshRenderer.sharedMaterial = isActive ? glowMaterial : noGlowMaterial;
        }
    }
}
