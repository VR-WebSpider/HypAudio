using System;
using UnityEngine;

namespace HypAudio
{
    /// <summary>
    /// Sound category presets for procedural audio synthesis.
    /// </summary>
    public enum HypSoundCategory
    {
        UIClick,
        Laser,
        Impact,
        Explosion,
        PowerUp,
        Footstep,
        AmbientDrone,
        Custom
    }

    /// <summary>
    /// Footstep surface types for procedural footstep variation.
    /// </summary>
    public enum HypSurfaceType
    {
        Generic,
        Stone,
        Dirt,
        Metal,
        Wood
    }

    /// <summary>
    /// High-performance algorithmic procedural sound synthesizer for HYP Audio.
    /// Synthesizes dynamic Foley, SFX, and ambient audio buffers directly in C# with zero external dependencies.
    /// </summary>
    public static class HypProceduralSynth
    {
        public const int DefaultSampleRate = 48000;

        /// <summary>
        /// Generates an AudioClip based on a high-level preset category and randomization seed.
        /// </summary>
        public static AudioClip GeneratePreset(
            HypSoundCategory category, 
            string clipName = "HypAudio_Generated", 
            int sampleRate = DefaultSampleRate, 
            int seed = -1,
            HypSurfaceType surface = HypSurfaceType.Generic)
        {
            var prng = seed >= 0 ? new System.Random(seed) : new System.Random();

            switch (category)
            {
                case HypSoundCategory.UIClick:
                    return GenerateUIClick(clipName, sampleRate, prng);
                case HypSoundCategory.Laser:
                    return GenerateLaser(clipName, sampleRate, prng);
                case HypSoundCategory.Impact:
                    return GenerateImpact(clipName, sampleRate, prng);
                case HypSoundCategory.Explosion:
                    return GenerateExplosion(clipName, sampleRate, prng);
                case HypSoundCategory.PowerUp:
                    return GeneratePowerUp(clipName, sampleRate, prng);
                case HypSoundCategory.Footstep:
                    return GenerateFootstep(clipName, surface, sampleRate, prng);
                case HypSoundCategory.AmbientDrone:
                    return GenerateAmbientDrone(clipName, sampleRate, prng);
                default:
                    return GenerateUIClick(clipName, sampleRate, prng);
            }
        }

        public static AudioClip GenerateUIClick(string name, int sampleRate, System.Random prng)
        {
            float duration = 0.05f + (float)prng.NextDouble() * 0.04f;
            int totalSamples = (int)(duration * sampleRate);
            float[] buffer = new float[totalSamples];

            float baseFreq = 800f + (float)prng.NextDouble() * 600f;
            float endFreq = baseFreq * 0.3f;

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / totalSamples;
                float currentFreq = Mathf.Lerp(baseFreq, endFreq, t);
                float env = Mathf.Exp(-t * 18f); // Fast exponential decay
                float sample = Mathf.Sin(2f * Mathf.PI * currentFreq * (float)i / sampleRate);
                buffer[i] = sample * env * 0.8f;
            }

            AudioClip clip = AudioClip.Create(name, totalSamples, 1, sampleRate, false);
            clip.SetData(buffer, 0);
            return clip;
        }

        public static AudioClip GenerateLaser(string name, int sampleRate, System.Random prng)
        {
            float duration = 0.18f + (float)prng.NextDouble() * 0.12f;
            int totalSamples = (int)(duration * sampleRate);
            float[] buffer = new float[totalSamples];

            float startFreq = 1800f + (float)prng.NextDouble() * 800f;
            float endFreq = 80f + (float)prng.NextDouble() * 60f;

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / totalSamples;
                float freq = Mathf.Lerp(startFreq, endFreq, Mathf.Pow(t, 0.5f));
                float env = Mathf.Pow(1f - t, 1.4f);
                float sample = Mathf.Sin(2f * Mathf.PI * freq * (float)i / sampleRate);
                // Subtle square wave saturation
                sample = Mathf.Clamp(sample * 1.5f, -1f, 1f);
                buffer[i] = sample * env * 0.75f;
            }

            AudioClip clip = AudioClip.Create(name, totalSamples, 1, sampleRate, false);
            clip.SetData(buffer, 0);
            return clip;
        }

        public static AudioClip GenerateImpact(string name, int sampleRate, System.Random prng)
        {
            float duration = 0.35f + (float)prng.NextDouble() * 0.2f;
            int totalSamples = (int)(duration * sampleRate);
            float[] buffer = new float[totalSamples];

            float subFreq = 120f + (float)prng.NextDouble() * 40f;
            float filteredNoise = 0f;

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / totalSamples;
                float rawNoise = ((float)prng.NextDouble() * 2f) - 1f;
                // Low-pass filter noise
                filteredNoise = Mathf.Lerp(filteredNoise, rawNoise, 0.25f);

                float subKick = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(subFreq, 30f, t) * (float)i / sampleRate);
                float noiseEnv = Mathf.Exp(-t * 22f);
                float subEnv = Mathf.Exp(-t * 8f);

                float mixed = (filteredNoise * noiseEnv * 0.6f) + (subKick * subEnv * 0.7f);
                buffer[i] = Mathf.Clamp(mixed, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, totalSamples, 1, sampleRate, false);
            clip.SetData(buffer, 0);
            return clip;
        }

        public static AudioClip GenerateExplosion(string name, int sampleRate, System.Random prng)
        {
            float duration = 1.2f + (float)prng.NextDouble() * 0.6f;
            int totalSamples = (int)(duration * sampleRate);
            float[] buffer = new float[totalSamples];

            float lastSample = 0f;
            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / totalSamples;
                float white = ((float)prng.NextDouble() * 2f) - 1f;
                // Integrate white noise into brownian noise for deep rumble
                lastSample = (lastSample + (0.02f * white)) / 1.02f;
                float rumble = lastSample * 3.5f;

                float subBass = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(65f, 22f, t) * (float)i / sampleRate);
                float env = Mathf.Pow(1f - t, 2.5f);

                float mix = (rumble * 0.8f) + (subBass * 0.4f * Mathf.Exp(-t * 3f));
                buffer[i] = Mathf.Clamp(mix * env, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, totalSamples, 1, sampleRate, false);
            clip.SetData(buffer, 0);
            return clip;
        }

        public static AudioClip GeneratePowerUp(string name, int sampleRate, System.Random prng)
        {
            float duration = 0.5f + (float)prng.NextDouble() * 0.2f;
            int totalSamples = (int)(duration * sampleRate);
            float[] buffer = new float[totalSamples];

            float baseFreq = 220f + (float)prng.NextDouble() * 60f;
            int steps = 5;

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / totalSamples;
                int stepIndex = Mathf.Clamp((int)(t * steps), 0, steps - 1);
                // Major pentatonic arpeggio multipliers: 1, 1.25 (3rd), 1.333 (4th), 1.5 (5th), 2.0 (octave)
                float[] multipliers = { 1f, 1.25f, 1.333f, 1.5f, 2f };
                float freq = baseFreq * multipliers[stepIndex];

                float wave = Mathf.Sin(2f * Mathf.PI * freq * (float)i / sampleRate);
                // Add harmonic sheen
                wave += 0.3f * Mathf.Sin(4f * Mathf.PI * freq * (float)i / sampleRate);
                float env = Mathf.Sin(t * Mathf.PI);

                buffer[i] = wave * env * 0.6f;
            }

            AudioClip clip = AudioClip.Create(name, totalSamples, 1, sampleRate, false);
            clip.SetData(buffer, 0);
            return clip;
        }

        public static AudioClip GenerateFootstep(string name, HypSurfaceType surface, int sampleRate, System.Random prng)
        {
            float duration = 0.14f;
            int totalSamples = (int)(duration * sampleRate);
            float[] buffer = new float[totalSamples];

            float cutoff = 0.3f;
            float resonanceFreq = 160f;

            switch (surface)
            {
                case HypSurfaceType.Stone:
                    cutoff = 0.55f;
                    resonanceFreq = 280f;
                    break;
                case HypSurfaceType.Metal:
                    cutoff = 0.75f;
                    resonanceFreq = 540f;
                    break;
                case HypSurfaceType.Wood:
                    cutoff = 0.25f;
                    resonanceFreq = 190f;
                    break;
                case HypSurfaceType.Dirt:
                default:
                    cutoff = 0.2f;
                    resonanceFreq = 130f;
                    break;
            }

            // Pitch jitter
            resonanceFreq *= (0.92f + (float)prng.NextDouble() * 0.16f);
            float filteredNoise = 0f;

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / totalSamples;
                float white = ((float)prng.NextDouble() * 2f) - 1f;
                filteredNoise = Mathf.Lerp(filteredNoise, white, cutoff);

                float body = Mathf.Sin(2f * Mathf.PI * resonanceFreq * (float)i / sampleRate);
                float env = Mathf.Exp(-t * 32f);

                buffer[i] = ((filteredNoise * 0.4f) + (body * 0.6f)) * env;
            }

            AudioClip clip = AudioClip.Create(name, totalSamples, 1, sampleRate, false);
            clip.SetData(buffer, 0);
            return clip;
        }

        public static AudioClip GenerateAmbientDrone(string name, int sampleRate, System.Random prng)
        {
            float duration = 3.0f;
            int totalSamples = (int)(duration * sampleRate);
            float[] buffer = new float[totalSamples];

            float baseFreq = 55f + (float)prng.NextDouble() * 20f; // A1 bass drone
            float detune = 0.7f;

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / totalSamples;
                float osc1 = Mathf.Sin(2f * Mathf.PI * baseFreq * (float)i / sampleRate);
                float osc2 = Mathf.Sin(2f * Mathf.PI * (baseFreq + detune) * (float)i / sampleRate);
                float osc3 = Mathf.Sin(2f * Mathf.PI * (baseFreq * 2f) * (float)i / sampleRate) * 0.35f;

                // Smooth looping envelope (fade in at start, fade out at end for seamless looping)
                float fadeIn = Mathf.Clamp01(t * 10f);
                float fadeOut = Mathf.Clamp01((1f - t) * 10f);
                float loopEnv = fadeIn * fadeOut;

                buffer[i] = ((osc1 + osc2 + osc3) / 2.35f) * loopEnv * 0.7f;
            }

            AudioClip clip = AudioClip.Create(name, totalSamples, 1, sampleRate, false);
            clip.SetData(buffer, 0);
            return clip;
        }
    }
}
