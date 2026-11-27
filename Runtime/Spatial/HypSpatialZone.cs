using UnityEngine;

namespace HypAudio
{
    public enum HypZoneShape
    {
        Box,
        Sphere
    }

    /// <summary>
    /// Defines a 3D acoustic spatial zone (e.g. Cathedral, Cave, Underwater, Forest)
    /// that modifies ambient sound beds and reverb filters when the listener enters the zone.
    /// </summary>
    [AddComponentMenu("HYP/Hyp Spatial Zone")]
    [RequireComponent(typeof(Collider))]
    public class HypSpatialZone : MonoBehaviour
    {
        [Header("Zone Shape")]
        [SerializeField] private HypZoneShape _zoneShape = HypZoneShape.Box;
        [SerializeField] private Vector3 _boxSize = new Vector3(10f, 6f, 10f);
        [SerializeField] private float _sphereRadius = 8f;

        [Header("Acoustics & Reverb")]
        [SerializeField] private AudioReverbPreset _reverbPreset = AudioReverbPreset.Room;
        [Range(100f, 22000f)]
        [SerializeField] private float _lowPassCutoff = 22000f;

        [Header("Zone Ambience")]
        [SerializeField] private HypAudioCue _ambientCue;
        [Range(0f, 1f)]
        [SerializeField] private float _ambientVolume = 0.8f;
        [SerializeField] private float _fadeTime = 1.5f;

        [Header("Gizmo Visualization")]
        [SerializeField] private Color _gizmoColor = new Color(0.23f, 0.51f, 0.96f, 0.35f);

        private AudioReverbZone _reverbZone;
        private HypAudioSource _activeAmbience;
        private Collider _collider;

        public HypZoneShape Shape => _zoneShape;
        public Vector3 BoxSize => _boxSize;
        public float SphereRadius => _sphereRadius;
        public AudioReverbPreset ReverbPreset => _reverbPreset;
        public float AmbientVolume => _ambientVolume;
        public float LowPassCutoff => _lowPassCutoff;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
            _collider.isTrigger = true;
            SetupReverbZone();
        }

        private void SetupReverbZone()
        {
            _reverbZone = GetComponent<AudioReverbZone>();
            if (_reverbZone == null)
            {
                _reverbZone = gameObject.AddComponent<AudioReverbZone>();
            }
            _reverbZone.reverbPreset = _reverbPreset;
            _reverbZone.minDistance = 1f;
            _reverbZone.maxDistance = Mathf.Max(_boxSize.x, _sphereRadius * 2f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("MainCamera") || other.GetComponent<AudioListener>() != null)
            {
                OnListenerEnter();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("MainCamera") || other.GetComponent<AudioListener>() != null)
            {
                OnListenerExit();
            }
        }

        private void OnListenerEnter()
        {
            if (_ambientCue != null)
            {
                _activeAmbience = HypAudioManager.Play2D(_ambientCue);
                if (_activeAmbience != null && _activeAmbience.Source != null)
                {
                    _activeAmbience.Source.loop = true;
                    _activeAmbience.Source.volume = _ambientVolume;
                    if (_lowPassCutoff < 21000f)
                    {
                        _activeAmbience.SetLowPassFilter(_lowPassCutoff);
                    }
                }
            }
        }

        private void OnListenerExit()
        {
            if (_activeAmbience != null)
            {
                _activeAmbience.FadeOutAndStop(_fadeTime);
                _activeAmbience = null;
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = _gizmoColor;
            Gizmos.matrix = transform.localToWorldMatrix;

            if (_zoneShape == HypZoneShape.Box)
            {
                Gizmos.DrawCube(Vector3.zero, _boxSize);
                Gizmos.color = new Color(_gizmoColor.r, _gizmoColor.g, _gizmoColor.b, 0.9f);
                Gizmos.DrawWireCube(Vector3.zero, _boxSize);
            }
            else
            {
                Gizmos.DrawSphere(Vector3.zero, _sphereRadius);
                Gizmos.color = new Color(_gizmoColor.r, _gizmoColor.g, _gizmoColor.b, 0.9f);
                Gizmos.DrawWireSphere(Vector3.zero, _sphereRadius);
            }
        }
    }
}
