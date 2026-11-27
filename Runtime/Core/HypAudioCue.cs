using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace HypAudio
{
    public enum HypClipSelectionMode
    {
        Random,
        RoundRobin,
        Shuffle
    }

    /// <summary>
    /// ScriptableObject defining an audio event cue with smart variations,
    /// pitch/volume randomization, polyphony throttling, and spatial properties.
    /// </summary>
    [CreateAssetMenu(fileName = "New_HypAudioCue", menuName = "HYP/Audio Cue", order = 100)]
    public class HypAudioCue : ScriptableObject
    {
        [Header("Audio Clips")]
        [Tooltip("Collection of audio variations for this cue.")]
        [SerializeField] private AudioClip[] _clips;

        [Tooltip("How clips are selected when played repeatedly.")]
        [SerializeField] private HypClipSelectionMode _selectionMode = HypClipSelectionMode.Random;

        [Header("Volume & Pitch Dynamics")]
        [Range(0f, 1f)]
        [SerializeField] private float _minVolume = 0.85f;
        [Range(0f, 1f)]
        [SerializeField] private float _maxVolume = 1.0f;

        [Range(0.2f, 3f)]
        [SerializeField] private float _minPitch = 0.95f;
        [Range(0.2f, 3f)]
        [SerializeField] private float _maxPitch = 1.05f;

        [Header("Concurrency & Throttling")]
        [Tooltip("Minimum time (in seconds) required between successive playbacks of this cue to prevent auditory distortion/flanging.")]
        [SerializeField] private float _cooldown = 0.05f;

        [Tooltip("Maximum simultaneous voices allowed for this cue (0 = unlimited).")]
        [SerializeField] private int _maxPolyphony = 0;

        [Header("3D Spatial Settings")]
        [Range(0f, 1f)]
        [Tooltip("0 = 2D (UI, Music), 1 = 3D (Positional World Sound).")]
        [SerializeField] private float _spatialBlend = 1.0f;

        [SerializeField] private float _minDistance = 1.0f;
        [SerializeField] private float _maxDistance = 35.0f;
        [SerializeField] private AudioRolloffMode _rolloffMode = AudioRolloffMode.Logarithmic;

        [Header("Routing")]
        [SerializeField] private AudioMixerGroup _outputBus;

        [NonSerialized] private int _lastPlayedIndex = -1;
        [NonSerialized] private float _lastPlayTime = -999f;
        [NonSerialized] private List<int> _shufflePool;

        public AudioClip[] Clips => _clips;
        public HypClipSelectionMode SelectionMode => _selectionMode;
        public int MaxPolyphony => _maxPolyphony;
        public float Cooldown => _cooldown;
        public float SpatialBlend => _spatialBlend;
        public float MinDistance => _minDistance;
        public float MaxDistance => _maxDistance;
        public AudioRolloffMode RolloffMode => _rolloffMode;
        public AudioMixerGroup OutputBus => _outputBus;

        /// <summary>
        /// Checks if the cue is allowed to play based on its cooldown throttle.
        /// </summary>
        public bool CanPlay()
        {
            if (_cooldown <= 0f) return true;
            return (Time.unscaledTime - _lastPlayTime) >= _cooldown;
        }

        /// <summary>
        /// Registers a playback timestamp to enforce cooldown limits.
        /// </summary>
        public void MarkPlayed()
        {
            _lastPlayTime = Time.unscaledTime;
        }

        /// <summary>
        /// Gets the next AudioClip based on the configured selection mode.
        /// </summary>
        public AudioClip GetNextClip()
        {
            if (_clips == null || _clips.Length == 0) return null;
            if (_clips.Length == 1) return _clips[0];

            int selectedIndex = 0;

            switch (_selectionMode)
            {
                case HypClipSelectionMode.RoundRobin:
                    selectedIndex = (_lastPlayedIndex + 1) % _clips.Length;
                    _lastPlayedIndex = selectedIndex;
                    break;

                case HypClipSelectionMode.Shuffle:
                    if (_shufflePool == null || _shufflePool.Count == 0)
                    {
                        _shufflePool = new List<int>(_clips.Length);
                        for (int i = 0; i < _clips.Length; i++) _shufflePool.Add(i);
                    }
                    int poolIndex = UnityEngine.Random.Range(0, _shufflePool.Count);
                    selectedIndex = _shufflePool[poolIndex];
                    _shufflePool.RemoveAt(poolIndex);
                    break;

                case HypClipSelectionMode.Random:
                default:
                    selectedIndex = UnityEngine.Random.Range(0, _clips.Length);
                    // Prevent immediate repetition if multiple clips exist
                    if (selectedIndex == _lastPlayedIndex && _clips.Length > 1)
                    {
                        selectedIndex = (selectedIndex + 1) % _clips.Length;
                    }
                    _lastPlayedIndex = selectedIndex;
                    break;
            }

            return _clips[selectedIndex];
        }

        public float GetRandomVolume()
        {
            return UnityEngine.Random.Range(_minVolume, _maxVolume);
        }

        public float GetRandomPitch()
        {
            return UnityEngine.Random.Range(_minPitch, _maxPitch);
        }

        /// <summary>
        /// Programmatically initializes an audio cue with clips and properties.
        /// Useful for runtime procedural cue creation.
        /// </summary>
        public void Initialize(AudioClip[] clips, float spatialBlend = 1f, float minPitch = 0.95f, float maxPitch = 1.05f)
        {
            _clips = clips;
            _spatialBlend = spatialBlend;
            _minPitch = minPitch;
            _maxPitch = maxPitch;
        }
    }
}
