using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace HypAudio
{
    /// <summary>
    /// Utility for encoding Unity AudioClips into standard uncompressed RIFF/WAV files.
    /// Supports 16-bit PCM encoding with custom sample rates up to 96kHz.
    /// </summary>
    public static class HypWavUtility
    {
        private const int HeaderSize = 44;
        private const short BitsPerSample = 16;

        /// <summary>
        /// Saves an AudioClip to disk as a 16-bit PCM WAV file.
        /// </summary>
        public static bool Save(string filepath, AudioClip clip)
        {
            if (clip == null)
            {
                Debug.LogError("[HypAudio] Cannot save null AudioClip as WAV.");
                return false;
            }

            try
            {
                string directory = Path.GetDirectoryName(filepath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using (var fileStream = new FileStream(filepath, FileMode.Create, FileAccess.Write))
                using (var writer = new BinaryWriter(fileStream))
                {
                    float[] samples = new float[clip.samples * clip.channels];
                    clip.GetData(samples, 0);

                    byte[] wavBytes = EncodeToWavBytes(samples, clip.channels, clip.frequency);
                    writer.Write(wavBytes);
                }

                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[HypAudio] Failed to save WAV file to '{filepath}': {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Encodes raw interleaved float audio samples into a valid RIFF/WAV byte array.
        /// </summary>
        public static byte[] EncodeToWavBytes(float[] samples, int channels, int sampleRate)
        {
            int subChunk2Size = samples.Length * (BitsPerSample / 8);
            int chunkSize = HeaderSize - 8 + subChunk2Size;
            short blockAlign = (short)(channels * (BitsPerSample / 8));
            int byteRate = sampleRate * blockAlign;

            byte[] wav = new byte[HeaderSize + subChunk2Size];
            using (var stream = new MemoryStream(wav))
            using (var writer = new BinaryWriter(stream))
            {
                // RIFF header
                writer.Write(Encoding.UTF8.GetBytes("RIFF"));
                writer.Write(chunkSize);
                writer.Write(Encoding.UTF8.GetBytes("WAVE"));

                // fmt sub-chunk
                writer.Write(Encoding.UTF8.GetBytes("fmt "));
                writer.Write(16); // Subchunk1Size for PCM
                writer.Write((short)1); // AudioFormat: 1 = PCM
                writer.Write((short)channels);
                writer.Write(sampleRate);
                writer.Write(byteRate);
                writer.Write(blockAlign);
                writer.Write(BitsPerSample);

                // data sub-chunk
                writer.Write(Encoding.UTF8.GetBytes("data"));
                writer.Write(subChunk2Size);

                // Write 16-bit PCM sample data
                for (int i = 0; i < samples.Length; i++)
                {
                    float clamped = Mathf.Clamp(samples[i], -1f, 1f);
                    short pcmSample = (short)(clamped * 32767f);
                    writer.Write(pcmSample);
                }
            }

            return wav;
        }
    }
}
