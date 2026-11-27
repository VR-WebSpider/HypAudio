using System;
using System.Collections.Generic;
using UnityEngine;

namespace HypAudio
{
    [Serializable]
    public class HypMusicStem
    {
        public string stemName = "Drums";
        public AudioClip clip;
        [Range(0f, 1f)] public float minIntensity = 0f;
        [Range(0f, 1f)] public float maxIntensity = 1f;
        [Range(0f, 1f)] public float targetVolume = 1f;

        [NonSerialized] public AudioSource source;
        [NonSerialized] public float currentVolume = 0f;
    }

    /// <summary>
    /// Interactive dynamic stem music controller.
    /// Plays synchronized multi-track audio layers that cross-fade seamlessly
    /// depending on dynamic gameplay intensity (e.g. ambient, tension, combat).
    /// </summary>
    [AddComponentMenu("HYP/Hyp Dynamic Music Player")]
    public class HypDynamicMusicPlayer : MonoBehaviour
    {
        [Header("Stems Configuration")]
        [SerializeField] private List<HypMusicStem> _stems = new List<HypMusicStem>();

        [Header("Playback Dynamics")]
        [Range(0f, 1f)]
        [SerializeField] private float _intensity = 0.0f;
        [SerializeField] private float _fadeSpeed = 2.5f;
        [SerializeField] private bool _autoPlayOnStart = true;

        public float Intensity
        {
            get => _intensity;
            set => _intensity = Mathf.Clamp01(value);
        }

        private void Start()
        {
            InitializeStemSources();
            if (_autoPlayOnStart)
            {
                PlayAllStems();
            }
        }

        private void InitializeStemSources()
        {
            foreach (var stem in _stems)
            {
                if (stem.clip == null) continue;

                var go = new GameObject($"Stem_{stem.stemName}");
                go.transform.SetParent(transform);

                var src = go.AddComponent<AudioSource>();
                src.clip = stem.clip;
                src.loop = true;
                src.playOnAwake = false;
                src.spatialBlend = 0f; // 2D background music
                src.volume = 0f;

                stem.source = src;
                stem.currentVolume = 0f;
            }
        }

        /// <summary>
        /// Starts all stem sources sample-synchronously on the DSP audio clock.
        /// </summary>
        public void PlayAllStems()
        {
            double dspStartTime = AudioSettings.dspTime + 0.1;
            foreach (var stem in _stems)
            {
                if (stem.source != null)
                {
                    stem.source.PlayScheduled(dspStartTime);
                }
            }
        }

        public void StopAllStems()
        {
            foreach (var stem in _stems)
            {
                if (stem.source != null)
                {
                    stem.source.Stop();
                }
            }
        }

        private void Update()
        {
            UpdateStemVolumes();
        }

        private void UpdateStemVolumes()
        {
            foreach (var stem in _stems)
            {
                if (stem.source == null) continue;

                // Calculate target volume based on intensity range
                float target = 0f;
                if (_intensity >= stem.minIntensity && _intensity <= stem.maxIntensity)
                {
                    target = stem.targetVolume;
                }

                stem.currentVolume = Mathf.MoveTowards(stem.currentVolume, target, Time.deltaTime * _fadeSpeed);
                stem.source.volume = stem.currentVolume * HypAudioManager.Instance.MusicVolume * HypAudioManager.Instance.MasterVolume;
            }
        }

        /// <summary>
        /// Sets a specific stem's target volume directly.
        /// </summary>
        public void SetStemTargetVolume(string stemName, float volume)
        {
            var match = _stems.Find(s => s.stemName.Equals(stemName, StringComparison.OrdinalIgnoreCase));
            if (match != null)
            {
                match.targetVolume = Mathf.Clamp01(volume);
            }
        }
    }
}
