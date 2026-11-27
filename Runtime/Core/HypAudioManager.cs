using System.Collections.Generic;
using UnityEngine;

namespace HypAudio
{
    /// <summary>
    /// Global audio manager and pooling coordinator for the HYP Audio system.
    /// Provides high-level zero-allocation sound playback and channel bus management.
    /// </summary>
    [AddComponentMenu("HYP/Hyp Audio Manager")]
    [DefaultExecutionOrder(-100)]
    public class HypAudioManager : MonoBehaviour
    {
        private static HypAudioManager _instance;
        public static HypAudioManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindAnyObjectByType<HypAudioManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("[HYP_AudioManager]");
                        _instance = go.AddComponent<HypAudioManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        [Header("Pooling Configuration")]
        [SerializeField] private int _initialPoolSize = 16;
        [SerializeField] private int _maxPoolSize = 64;

        [Header("Global Volume Buses")]
        [Range(0f, 1f)] [SerializeField] private float _masterVolume = 1.0f;
        [Range(0f, 1f)] [SerializeField] private float _sfxVolume = 1.0f;
        [Range(0f, 1f)] [SerializeField] private float _musicVolume = 1.0f;
        [Range(0f, 1f)] [SerializeField] private float _ambienceVolume = 1.0f;

        private readonly Queue<HypAudioSource> _pool = new Queue<HypAudioSource>();
        private readonly List<HypAudioSource> _activeSources = new List<HypAudioSource>();
        private Transform _poolContainer;

        public float MasterVolume
        {
            get => _masterVolume;
            set
            {
                _masterVolume = Mathf.Clamp01(value);
                AudioListener.volume = _masterVolume;
            }
        }

        public float SFXVolume
        {
            get => _sfxVolume;
            set => _sfxVolume = Mathf.Clamp01(value);
        }

        public float MusicVolume
        {
            get => _musicVolume;
            set => _musicVolume = Mathf.Clamp01(value);
        }

        public float AmbienceVolume
        {
            get => _ambienceVolume;
            set => _ambienceVolume = Mathf.Clamp01(value);
        }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
                InitializePool();
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }

        private void InitializePool()
        {
            _poolContainer = new GameObject("AudioSource_Pool").transform;
            _poolContainer.SetParent(transform);

            for (int i = 0; i < _initialPoolSize; i++)
            {
                CreateNewPooledSource();
            }
        }

        private HypAudioSource CreateNewPooledSource()
        {
            var go = new GameObject($"HypAudioSource_Pooled_{_pool.Count + _activeSources.Count}");
            go.transform.SetParent(_poolContainer);
            var src = go.AddComponent<HypAudioSource>();
            src.SetPoolCallback(ReturnToPool);
            go.SetActive(false);
            _pool.Enqueue(src);
            return src;
        }

        private HypAudioSource GetSource()
        {
            HypAudioSource source;
            if (_pool.Count > 0)
            {
                source = _pool.Dequeue();
            }
            else if (_activeSources.Count < _maxPoolSize)
            {
                source = CreateNewPooledSource();
                _pool.Dequeue(); // remove since CreateNewPooledSource enqueues it
            }
            else
            {
                // Steal oldest active source
                source = _activeSources[0];
                _activeSources.RemoveAt(0);
                source.Source.Stop();
            }

            source.gameObject.SetActive(true);
            _activeSources.Add(source);
            return source;
        }

        private void ReturnToPool(HypAudioSource source)
        {
            if (source == null) return;

            _activeSources.Remove(source);
            source.Source.Stop();
            source.transform.SetParent(_poolContainer);
            source.gameObject.SetActive(false);
            _pool.Enqueue(source);
        }

        /// <summary>
        /// Plays an audio cue in 2D space (UI, HUD, or non-diegetic sound).
        /// </summary>
        public static HypAudioSource Play2D(HypAudioCue cue)
        {
            if (cue == null) return null;
            var source = Instance.GetSource();
            source.transform.position = Vector3.zero;
            source.Play(cue);
            return source;
        }

        /// <summary>
        /// Plays an audio cue positioned at world coordinates with 3D spatial attenuation.
        /// </summary>
        public static HypAudioSource PlayAtPosition(HypAudioCue cue, Vector3 position)
        {
            if (cue == null) return null;
            var source = Instance.GetSource();
            source.transform.position = position;
            source.Play(cue);
            return source;
        }

        /// <summary>
        /// Plays an audio cue attached to a moving Transform in the scene.
        /// </summary>
        public static HypAudioSource PlayAttached(HypAudioCue cue, Transform parent)
        {
            if (cue == null || parent == null) return null;
            var source = Instance.GetSource();
            source.transform.SetParent(parent);
            source.transform.localPosition = Vector3.zero;
            source.Play(cue);
            return source;
        }
    }
}
