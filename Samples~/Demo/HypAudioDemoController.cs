using UnityEngine;

namespace HypAudio.Demo
{
    /// <summary>
    /// Interactive demonstration controller for HYP Audio.
    /// Provides on-screen GUI and keyboard controls to trigger procedural SFX,
    /// test 3D spatial orbit audio, and drive dynamic stem music intensity.
    /// </summary>
    public class HypAudioDemoController : MonoBehaviour
    {
        [Header("Audio Cues")]
        [SerializeField] private HypAudioCue _uiCue;
        [SerializeField] private HypAudioCue _impactCue;
        [SerializeField] private HypAudioCue _laserCue;
        [SerializeField] private HypAudioCue _explosionCue;
        [SerializeField] private HypAudioCue _footstepCue;

        [Header("Dynamic Music Rig")]
        [SerializeField] private HypDynamicMusicPlayer _musicPlayer;

        [Header("Spatial Orbit Test")]
        [SerializeField] private Transform _orbitingEmitter;
        [SerializeField] private float _orbitRadius = 6f;
        [SerializeField] private float _orbitSpeed = 1.5f;

        private float _orbitAngle;
        private float _musicIntensity = 0.2f;

        private void Start()
        {
            // If cues are null, create procedural fallback clips at runtime
            if (_uiCue == null)
            {
                _uiCue = ScriptableObject.CreateInstance<HypAudioCue>();
                _uiCue.Initialize(new[] { HypProceduralSynth.GeneratePreset(HypSoundCategory.UIClick, "UI_Click") }, 0f);
            }

            if (_impactCue == null)
            {
                _impactCue = ScriptableObject.CreateInstance<HypAudioCue>();
                _impactCue.Initialize(new[] { HypProceduralSynth.GeneratePreset(HypSoundCategory.Impact, "Impact_Heavy") }, 1f);
            }

            if (_laserCue == null)
            {
                _laserCue = ScriptableObject.CreateInstance<HypAudioCue>();
                _laserCue.Initialize(new[] { HypProceduralSynth.GeneratePreset(HypSoundCategory.Laser, "Laser_Zap") }, 1f);
            }

            if (_explosionCue == null)
            {
                _explosionCue = ScriptableObject.CreateInstance<HypAudioCue>();
                _explosionCue.Initialize(new[] { HypProceduralSynth.GeneratePreset(HypSoundCategory.Explosion, "Explosion_Rumble") }, 1f);
            }

            if (_footstepCue == null)
            {
                _footstepCue = ScriptableObject.CreateInstance<HypAudioCue>();
                _footstepCue.Initialize(new[] { HypProceduralSynth.GeneratePreset(HypSoundCategory.Footstep, "Footstep_Stone") }, 1f);
            }
        }

        private void Update()
        {
            // Keyboard shortcuts
            if (Input.GetKeyDown(KeyCode.Alpha1)) PlayUI();
            if (Input.GetKeyDown(KeyCode.Alpha2)) PlayLaser();
            if (Input.GetKeyDown(KeyCode.Alpha3)) PlayImpact();
            if (Input.GetKeyDown(KeyCode.Alpha4)) PlayExplosion();
            if (Input.GetKeyDown(KeyCode.Alpha5)) PlayFootstep();

            // Orbit spatial emitter
            if (_orbitingEmitter != null)
            {
                _orbitAngle += Time.deltaTime * _orbitSpeed;
                Vector3 offset = new Vector3(Mathf.Cos(_orbitAngle) * _orbitRadius, 0.5f, Mathf.Sin(_orbitAngle) * _orbitRadius);
                _orbitingEmitter.position = transform.position + offset;
            }
        }

        public void PlayUI() => HypAudioManager.Play2D(_uiCue);
        public void PlayLaser() => HypAudioManager.PlayAtPosition(_laserCue, _orbitingEmitter != null ? _orbitingEmitter.position : transform.position + Vector3.forward * 2f);
        public void PlayImpact() => HypAudioManager.PlayAtPosition(_impactCue, transform.position + Vector3.forward * 3f);
        public void PlayExplosion() => HypAudioManager.PlayAtPosition(_explosionCue, transform.position + Vector3.forward * 8f);
        public void PlayFootstep() => HypAudioManager.PlayAtPosition(_footstepCue, transform.position);

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(20, 20, 320, 420), GUI.skin.box);
            GUILayout.Label("HYP AUDIO INTERACTIVE SHOWCASE", GUI.skin.box);
            GUILayout.Space(6);

            GUILayout.Label("Procedural Sound Trigger Cues:");
            if (GUILayout.Button("[1] Play 2D UI Click")) PlayUI();
            if (GUILayout.Button("[2] Play Orbiting 3D Laser")) PlayLaser();
            if (GUILayout.Button("[3] Play 3D Impact")) PlayImpact();
            if (GUILayout.Button("[4] Play 3D Explosion")) PlayExplosion();
            if (GUILayout.Button("[5] Play Footstep")) PlayFootstep();

            GUILayout.Space(10);
            GUILayout.Label($"Dynamic Music Intensity: {_musicIntensity:P0}");
            float newIntensity = GUILayout.HorizontalSlider(_musicIntensity, 0f, 1f);
            if (Mathf.Abs(newIntensity - _musicIntensity) > 0.001f)
            {
                _musicIntensity = newIntensity;
                if (_musicPlayer != null)
                {
                    _musicPlayer.Intensity = _musicIntensity;
                }
            }

            GUILayout.Space(10);
            GUILayout.Label("Master Volume Bus:");
            float vol = GUILayout.HorizontalSlider(HypAudioManager.Instance.MasterVolume, 0f, 1f);
            if (Mathf.Abs(vol - HypAudioManager.Instance.MasterVolume) > 0.001f)
            {
                HypAudioManager.Instance.MasterVolume = vol;
            }

            GUILayout.EndArea();
        }
    }
}
