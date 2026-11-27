using UnityEngine;

namespace HypAudio
{
    /// <summary>
    /// Real-time dynamic acoustic occlusion raycaster.
    /// Checks for physical obstacles between this sound source and the AudioListener,
    /// dynamically applying low-pass filtering and volume attenuation.
    /// </summary>
    [RequireComponent(typeof(HypAudioSource))]
    [AddComponentMenu("HYP/Hyp Occlusion Raycaster")]
    public class HypOcclusionRaycaster : MonoBehaviour
    {
        [Header("Occlusion Settings")]
        [SerializeField] private LayerMask _occlusionLayers = ~0;
        [Range(100f, 5000f)]
        [SerializeField] private float _occludedFrequency = 650f;
        [Range(0f, 1f)]
        [SerializeField] private float _occludedVolumeDamping = 0.5f;
        [SerializeField] private float _smoothingSpeed = 8f;

        private HypAudioSource _hypSource;
        private Transform _listenerTransform;
        private float _currentCutoff = 22000f;
        private float _targetCutoff = 22000f;

        private void Start()
        {
            _hypSource = GetComponent<HypAudioSource>();
            FindListener();
        }

        private void FindListener()
        {
            var listener = FindAnyObjectByType<AudioListener>();
            if (listener != null)
            {
                _listenerTransform = listener.transform;
            }
        }

        private void Update()
        {
            if (_listenerTransform == null)
            {
                FindListener();
                if (_listenerTransform == null) return;
            }

            Vector3 direction = _listenerTransform.position - transform.position;
            float distance = direction.magnitude;

            if (Physics.Raycast(transform.position, direction.normalized, out RaycastHit hit, distance, _occlusionLayers))
            {
                // Obstructed by obstacle
                if (hit.transform != _listenerTransform)
                {
                    _targetCutoff = _occludedFrequency;
                    if (_hypSource != null && _hypSource.Source != null)
                    {
                        _hypSource.Source.volume = Mathf.Lerp(_hypSource.Source.volume, _hypSource.Source.volume * (1f - _occludedVolumeDamping), Time.deltaTime * _smoothingSpeed);
                    }
                }
                else
                {
                    _targetCutoff = 22000f;
                }
            }
            else
            {
                _targetCutoff = 22000f;
            }

            // Smooth interpolation
            _currentCutoff = Mathf.Lerp(_currentCutoff, _targetCutoff, Time.deltaTime * _smoothingSpeed);

            if (_currentCutoff < 21000f)
            {
                _hypSource.SetLowPassFilter(_currentCutoff);
            }
            else
            {
                _hypSource.RemoveLowPassFilter();
            }
        }
    }
}
