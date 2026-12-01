using UnityEngine;

namespace Spark
{
    [RequireComponent(typeof(AudioSource))]
    public class Multimeter : MonoBehaviour
    {
        [SerializeField, ReadOnly] private Terminal terminalA;
        [SerializeField, ReadOnly] private Terminal terminalB;
        [SerializeField] private GameObject outlinePrefab;

        private GameObject outlineA;
        private GameObject outlineB;
        private AudioSource audioSource;

        private void Start()
        {
            CircuitSolver.Instance.OnCircuitChanged += CheckConnection;

            audioSource = GetComponent<AudioSource>();
            audioSource.loop = true;
        }

        private void OnDestroy()
        {
            CircuitSolver.Instance.OnCircuitChanged -= CheckConnection;

            RemoveOutlines();
        }

        public void TryProbeTerminal(Terminal terminal)
        {
            if (!terminal || TryRemoveProbe(terminal)) { return; }

            if (!terminalA && terminalB != terminal)
            {
                if (TryCreateOutline(terminal, out GameObject outline))
                {
                    terminalA = terminal;
                    outlineA = outline;
                }
            }
            else if (!terminalB && terminalA != terminal)
            {
                if (TryCreateOutline(terminal, out GameObject outline))
                {
                    terminalB = terminal;
                    outlineB = outline;
                }
            }

            CheckConnection();
        }

        private bool TryCreateOutline(Terminal terminal, out GameObject outline)
        {
            if (!outlinePrefab) 
            { 
                outline = null; 
                return false; 
            }

            outline = Instantiate(outlinePrefab, terminal.transform);
            outline.transform.SetPositionAndRotation(terminal.transform.position, terminal.transform.rotation);

            return outline;
        }

        private bool TryRemoveProbe(Terminal terminal)
        {
            if (terminalA == terminal)
            {
                RemoveProbe(ref terminalA, ref outlineA);
                return true;
            }
            if (terminalB == terminal)
            {
                RemoveProbe(ref terminalB, ref outlineB);
                return true;
            }

            return false;
        }

        private void CheckConnection()
        {
            if (!terminalA || !terminalB) { return; }

            bool isConnected = CircuitSolver.Instance.AreTerminalsConnected(terminalA, terminalB);

            if (isConnected && !audioSource.isPlaying)
            {
                audioSource.Play();
            }
            else if (!isConnected && audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }

        private void RemoveProbe(ref Terminal terminal, ref GameObject outline)
        {
            if (!outline) { return; }

            Destroy(outline);
            outline = null;
            terminal = null;

            audioSource.Stop();
        }

        private void RemoveOutlines()
        {
            RemoveProbe(ref terminalA, ref outlineA);
            RemoveProbe(ref terminalB, ref outlineB);
        }
    }
}
