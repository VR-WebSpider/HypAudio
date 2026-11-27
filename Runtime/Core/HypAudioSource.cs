using System;
using System.Collections;
using UnityEngine;

namespace HypAudio
{
    /// <summary>
    /// Managed audio emitter component that plays HypAudioCues with dynamic variation,
    /// automatic pooling recycling, and smooth fading capabilities.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    [AddComponentMenu("HYP/Hyp Audio Source")]
    public class HypAudioSource : MonoBehaviour
    {
        private AudioSource _audioSource;
        private AudioLowPassFilter _lowPassFilter;
        private Coroutine _fadeCoroutine;
        private bool _isPooled;
        private Action<HypAudioSource> _onCompleteReturnToPool;

        public AudioSource Source
        {
            get
            {
                if (_audioSource == null) _audioSource = GetComponent<AudioSource>();
                return _audioSource;
            }
        }

        public bool IsPlaying => Source != null && Source.isPlaying;

        private void Awake()
        {
            if (_audioSource == null) _audioSource = GetComponent<AudioSource>();
            _lowPassFilter = GetComponent<AudioLowPassFilter>();
        }

        /// <summary>
        /// Configures this source for pooled recycling.
        /// </summary>
        public void SetPoolCallback(Action<HypAudioSource> returnAction)
        {
            _isPooled = true;
            _onCompleteReturnToPool = returnAction;
        }

        /// <summary>
        /// Plays an audio cue with its randomized variations and 3D spatial settings.
        /// </summary>
        public void Play(HypAudioCue cue)
        {
            if (cue == null) return;
            if (!cue.CanPlay()) return;

            AudioClip clip = cue.GetNextClip();
            if (clip == null) return;

            cue.MarkPlayed();

            if (_fadeCoroutine != null)
            {
                StopCoroutine(_fadeCoroutine);
                _fadeCoroutine = null;
            }

            Source.clip = clip;
            Source.volume = cue.GetRandomVolume();
            Source.pitch = cue.GetRandomPitch();
            Source.spatialBlend = cue.SpatialBlend;
            Source.minDistance = cue.MinDistance;
            Source.maxDistance = cue.MaxDistance;
            Source.rolloffMode = cue.RolloffMode;
            Source.outputAudioMixerGroup = cue.OutputBus;

            Source.Play();

            if (_isPooled && !Source.loop)
            {
                StartCoroutine(AutoRecycleRoutine(clip.length / Mathf.Max(0.1f, Source.pitch)));
            }
        }

        /// <summary>
        /// Plays a one-shot clip with pitch and volume variation.
        /// </summary>
        public void PlayOneShot(HypAudioCue cue)
        {
            if (cue == null || !cue.CanPlay()) return;
            AudioClip clip = cue.GetNextClip();
            if (clip == null) return;

            cue.MarkPlayed();
            Source.pitch = cue.GetRandomPitch();
            Source.PlayOneShot(clip, cue.GetRandomVolume());
        }

        /// <summary>
        /// Adjusts the cut-off frequency of the low-pass filter (for muffled / occluded effects).
        /// </summary>
        public void SetLowPassFilter(float cutoffFrequency)
        {
            if (_lowPassFilter == null)
            {
                _lowPassFilter = gameObject.AddComponent<AudioLowPassFilter>();
            }
            _lowPassFilter.cutoffFrequency = Mathf.Clamp(cutoffFrequency, 10f, 22000f);
        }

        public void RemoveLowPassFilter()
        {
            if (_lowPassFilter != null)
            {
                Destroy(_lowPassFilter);
                _lowPassFilter = null;
            }
        }

        /// <summary>
        /// Smoothly fades out the audio over a given duration and stops playback.
        /// </summary>
        public void FadeOutAndStop(float duration)
        {
            if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = StartCoroutine(FadeOutRoutine(duration));
        }

        private IEnumerator FadeOutRoutine(float duration)
        {
            float startVol = Source.volume;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                Source.volume = Mathf.Lerp(startVol, 0f, elapsed / duration);
                yield return null;
            }

            Source.Stop();
            Source.volume = startVol;
            _fadeCoroutine = null;

            if (_isPooled)
            {
                _onCompleteReturnToPool?.Invoke(this);
            }
        }

        private IEnumerator AutoRecycleRoutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!Source.isPlaying)
            {
                _onCompleteReturnToPool?.Invoke(this);
            }
        }
    }
}
