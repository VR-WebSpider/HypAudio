using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace HypAudio.Editor
{
    /// <summary>
    /// Dockable Studio Window for HYP Audio in Unity.
    /// Features procedural Foley & SFX generation, dynamic stem control,
    /// 3D acoustic spatialization, and batch sound bank management.
    /// </summary>
    public class HypAudioStudioWindow : EditorWindow
    {
        private enum StudioTab
        {
            Generator,
            DynamicStems,
            SpatialLab,
            SoundBank,
            Settings
        }

        [SerializeField] private StudioTab _currentTab = StudioTab.Generator;
        private Vector2 _scrollPos;

        // Generator fields
        private HypSoundCategory _category = HypSoundCategory.Impact;
        private HypSurfaceType _surface = HypSurfaceType.Stone;
        private string _clipName = "Hyp_Impact_01";
        private int _sampleRate = 48000;
        private int _seed = 42;
        private bool _autoCreateCue = true;
        private AudioClip _lastPreviewClip;

        // Stem Mixer fields
        private float _testIntensity = 0.5f;

        // Settings fields
        private string _outputDirectory = "Assets/Audio/HypAudio/Generated";

        [MenuItem("Window/HYP/HypAudio Studio", false, 2050)]
        [MenuItem("Tools/HYP Audio/Open Studio", false, 1)]
        public static void OpenWindow()
        {
            var window = GetWindow<HypAudioStudioWindow>("HYP Audio");
            window.minSize = new Vector2(480, 560);
            window.Show();
        }

        private void OnEnable()
        {
            titleContent = new GUIContent("HYP Audio", HypAudioEditorUtils.LogoTexture);
            _outputDirectory = EditorPrefs.GetString("HypAudio_OutputDir", "Assets/Audio/HypAudio/Generated");
        }

        private void OnGUI()
        {
            HypAudioEditorUtils.DrawBannerHeader();
            DrawToolbarTabs();

            _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);
            EditorGUILayout.Space(6);

            switch (_currentTab)
            {
                case StudioTab.Generator:
                    DrawGeneratorTab();
                    break;
                case StudioTab.DynamicStems:
                    DrawDynamicStemsTab();
                    break;
                case StudioTab.SpatialLab:
                    DrawSpatialLabTab();
                    break;
                case StudioTab.SoundBank:
                    DrawSoundBankTab();
                    break;
                case StudioTab.Settings:
                    DrawSettingsTab();
                    break;
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawToolbarTabs()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            string[] tabs = { "SFX Generator", "Dynamic Stems", "Spatial Lab", "Sound Bank", "Settings" };
            for (int i = 0; i < tabs.Length; i++)
            {
                bool isSelected = (int)_currentTab == i;
                GUI.color = isSelected ? HypAudioEditorUtils.PrimaryBlue : Color.white;
                if (GUILayout.Toggle(isSelected, tabs[i], EditorStyles.toolbarButton, GUILayout.ExpandWidth(true)))
                {
                    _currentTab = (StudioTab)i;
                }
            }
            GUI.color = Color.white;
            EditorGUILayout.EndHorizontal();
        }

        #region TAB 1: SFX & FOLEY GENERATOR
        private void DrawGeneratorTab()
        {
            HypAudioEditorUtils.BeginCard("Procedural Foley & Sound FX Generator");
            EditorGUILayout.HelpBox("Synthesize dynamic sound effects, UI audio, and Foley in real-time. Audition instantly or save as lossless WAVs directly into your Unity project.", MessageType.Info);

            EditorGUILayout.Space(4);
            _category = (HypSoundCategory)EditorGUILayout.EnumPopup("Sound Category", _category);

            if (_category == HypSoundCategory.Footstep)
            {
                _surface = (HypSurfaceType)EditorGUILayout.EnumPopup("Surface Material", _surface);
            }

            _clipName = EditorGUILayout.TextField("Clip Name", _clipName);

            EditorGUILayout.BeginHorizontal();
            _sampleRate = EditorGUILayout.IntPopup("Sample Rate", _sampleRate,
                new[] { "44.1 kHz (Standard)", "48.0 kHz (Cinema / Broadcast)", "96.0 kHz (Audiophile Lossless)" },
                new[] { 44100, 48000, 96000 });
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            _seed = EditorGUILayout.IntField("Variation Seed", _seed);
            if (GUILayout.Button("Randomize", GUILayout.Width(80)))
            {
                _seed = UnityEngine.Random.Range(1000, 99999);
                GUI.FocusControl(null);
            }
            EditorGUILayout.EndHorizontal();

            _autoCreateCue = EditorGUILayout.Toggle(new GUIContent("Auto-Create Audio Cue", "Automatically generate a ready-to-use HypAudioCue ScriptableObject when saving."), _autoCreateCue);
            HypAudioEditorUtils.EndCard();

            EditorGUILayout.Space(6);
            HypAudioEditorUtils.BeginCard("Audition & Export Actions");

            EditorGUILayout.BeginHorizontal();
            GUI.backgroundColor = new Color(0.2f, 0.6f, 1f);
            if (GUILayout.Button("▶ Audition Preview", GUILayout.Height(34)))
            {
                GenerateAndPreview();
            }
            GUI.backgroundColor = Color.white;

            if (GUILayout.Button("■ Stop", GUILayout.Width(60), GUILayout.Height(34)))
            {
                HypAudioEditorUtils.StopAllClipsInEditor();
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(4);

            GUI.backgroundColor = new Color(0.18f, 0.75f, 0.45f);
            if (GUILayout.Button("💾 Synthesize & Save to Project", GUILayout.Height(36)))
            {
                SynthesizeAndSave();
            }
            GUI.backgroundColor = Color.white;

            HypAudioEditorUtils.EndCard();
        }

        private void GenerateAndPreview()
        {
            _lastPreviewClip = HypProceduralSynth.GeneratePreset(_category, _clipName, _sampleRate, _seed, _surface);
            if (_lastPreviewClip != null)
            {
                HypAudioEditorUtils.PlayClipInEditor(_lastPreviewClip);
            }
        }

        private void SynthesizeAndSave()
        {
            AudioClip clip = HypProceduralSynth.GeneratePreset(_category, _clipName, _sampleRate, _seed, _surface);
            if (clip == null) return;

            if (!Directory.Exists(_outputDirectory))
            {
                Directory.CreateDirectory(_outputDirectory);
            }

            string filename = $"{_clipName}.wav";
            string fullPath = Path.Combine(_outputDirectory, filename);

            if (HypWavUtility.Save(fullPath, clip))
            {
                AssetDatabase.Refresh();
                var savedClip = AssetDatabase.LoadAssetAtPath<AudioClip>(fullPath);

                if (_autoCreateCue && savedClip != null)
                {
                    string cuePath = Path.Combine(_outputDirectory, $"{_clipName}_Cue.asset");
                    var cue = ScriptableObject.CreateInstance<HypAudioCue>();
                    cue.Initialize(new[] { savedClip }, _category == HypSoundCategory.UIClick ? 0f : 1f);
                    AssetDatabase.CreateAsset(cue, cuePath);
                    AssetDatabase.SaveAssets();
                    Selection.activeObject = cue;
                }
                else if (savedClip != null)
                {
                    Selection.activeObject = savedClip;
                }

                EditorUtility.DisplayDialog("HYP Audio", $"Successfully generated and saved '{filename}'!", "OK");
            }
        }
        #endregion

        #region TAB 2: DYNAMIC STEMS
        private void DrawDynamicStemsTab()
        {
            HypAudioEditorUtils.BeginCard("Interactive Dynamic Stem Engine");
            EditorGUILayout.HelpBox("Synchronize multi-track music stems (Ambient, Drums, Bass, Lead) that cross-fade in real time based on player intensity.", MessageType.Info);

            EditorGUILayout.Space(4);
            _testIntensity = EditorGUILayout.Slider("Game Intensity Preview", _testIntensity, 0f, 1f);

            // Visual bar indicators for stems
            DrawStemMeter("Ambient Layer", 0f, 1f, 1f);
            DrawStemMeter("Rhythm / Drums", 0.35f, 1f, Mathf.Clamp01((_testIntensity - 0.35f) / 0.35f));
            DrawStemMeter("Tension / Bass", 0.60f, 1f, Mathf.Clamp01((_testIntensity - 0.60f) / 0.40f));
            DrawStemMeter("Climax / Melody", 0.85f, 1f, Mathf.Clamp01((_testIntensity - 0.85f) / 0.15f));

            EditorGUILayout.Space(8);
            if (GUILayout.Button("Spawn Dynamic Music Player in Scene", GUILayout.Height(32)))
            {
                var go = new GameObject("HypDynamicMusicPlayer");
                go.AddComponent<HypDynamicMusicPlayer>();
                Selection.activeGameObject = go;
                Undo.RegisterCreatedObjectUndo(go, "Create Dynamic Music Player");
            }

            HypAudioEditorUtils.EndCard();
        }

        private void DrawStemMeter(string name, float triggerIntensity, float activeVolume, float currentVol)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(name, EditorStyles.boldLabel, GUILayout.Width(130));
            EditorGUILayout.LabelField($"Triggers at: {triggerIntensity:P0}", EditorStyles.miniLabel, GUILayout.Width(100));

            Rect rect = GUILayoutUtility.GetRect(100, 16);
            EditorGUI.DrawRect(rect, new Color(0.1f, 0.12f, 0.15f));
            Rect fillRect = new Rect(rect.x, rect.y, rect.width * currentVol, rect.height);
            EditorGUI.DrawRect(fillRect, Color.Lerp(HypAudioEditorUtils.PrimaryBlue, Color.green, currentVol));

            EditorGUILayout.LabelField($"{currentVol:P0}", GUILayout.Width(40));
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
        }
        #endregion

        #region TAB 3: SPATIAL ACOUSTIC LAB
        private void DrawSpatialLabTab()
        {
            HypAudioEditorUtils.BeginCard("3D Acoustic Environment & Spatial Zones");
            EditorGUILayout.HelpBox("Configure spatial reverb zones and line-of-sight acoustic occlusion raycasting.", MessageType.Info);

            EditorGUILayout.Space(6);
            if (GUILayout.Button("Create 3D Spatial Zone in Scene", GUILayout.Height(32)))
            {
                var go = new GameObject("HypSpatialZone_Cathedral");
                var boxCol = go.AddComponent<BoxCollider>();
                boxCol.isTrigger = true;
                boxCol.size = new Vector3(15f, 8f, 15f);
                go.AddComponent<HypSpatialZone>();
                Selection.activeGameObject = go;
                Undo.RegisterCreatedObjectUndo(go, "Create Spatial Zone");
            }

            EditorGUILayout.Space(4);
            if (GUILayout.Button("Attach Occlusion Raycaster to Selected Object", GUILayout.Height(30)))
            {
                if (Selection.activeGameObject != null)
                {
                    if (Selection.activeGameObject.GetComponent<HypOcclusionRaycaster>() == null)
                    {
                        Undo.AddComponent<HypOcclusionRaycaster>(Selection.activeGameObject);
                    }
                }
                else
                {
                    EditorUtility.DisplayDialog("HYP Audio", "Please select a GameObject with an AudioSource in the Hierarchy first.", "OK");
                }
            }

            HypAudioEditorUtils.EndCard();
        }
        #endregion

        #region TAB 4: SOUND BANK & ASSET HUB
        private void DrawSoundBankTab()
        {
            HypAudioEditorUtils.BeginCard("Sound Bank & Asset Batch Tools");
            EditorGUILayout.HelpBox("Scan project audio assets and batch convert selected clips into ready-to-use HypAudioCues.", MessageType.Info);

            EditorGUILayout.Space(6);
            if (GUILayout.Button("Create Audio Cues from Selected Clips in Project View", GUILayout.Height(32)))
            {
                CreateCuesFromSelection();
            }

            EditorGUILayout.Space(4);
            if (GUILayout.Button("Batch Optimize Selected Clips for Mobile", GUILayout.Height(28)))
            {
                OptimizeSelectedClips(AudioCompressionFormat.Vorbis, 70);
            }

            if (GUILayout.Button("Batch Optimize Selected Clips for Lossless PC/Console", GUILayout.Height(28)))
            {
                OptimizeSelectedClips(AudioCompressionFormat.PCM, 0);
            }

            HypAudioEditorUtils.EndCard();
        }

        private void CreateCuesFromSelection()
        {
            var selectedClips = Selection.GetFiltered<AudioClip>(SelectionMode.Assets);
            if (selectedClips.Length == 0)
            {
                EditorUtility.DisplayDialog("HYP Audio", "Please select one or more AudioClips in the Project window.", "OK");
                return;
            }

            string folder = AssetDatabase.GetAssetPath(selectedClips[0]);
            folder = Path.GetDirectoryName(folder);

            string cuePath = Path.Combine(folder, $"{selectedClips[0].name}_GroupCue.asset");
            var cue = ScriptableObject.CreateInstance<HypAudioCue>();
            cue.Initialize(selectedClips, 1f);
            AssetDatabase.CreateAsset(cue, cuePath);
            AssetDatabase.SaveAssets();

            Selection.activeObject = cue;
            EditorUtility.DisplayDialog("HYP Audio", $"Created Audio Cue at '{cuePath}' with {selectedClips.Length} variation(s)!", "OK");
        }

        private void OptimizeSelectedClips(AudioCompressionFormat compressionFormat, int quality)
        {
            var selectedClips = Selection.GetFiltered<AudioClip>(SelectionMode.Assets);
            foreach (var clip in selectedClips)
            {
                string path = AssetDatabase.GetAssetPath(clip);
                var importer = AssetImporter.GetAtPath(path) as AudioImporter;
                if (importer != null)
                {
                    var settings = importer.defaultSampleSettings;
                    settings.compressionFormat = compressionFormat;
                    if (quality > 0) settings.quality = quality / 100f;
                    importer.defaultSampleSettings = settings;
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
            }
            EditorUtility.DisplayDialog("HYP Audio", $"Updated import settings for {selectedClips.Length} clip(s).", "OK");
        }
        #endregion

        #region TAB 5: SETTINGS
        private void DrawSettingsTab()
        {
            HypAudioEditorUtils.BeginCard("Studio Configuration & Directories");

            EditorGUILayout.BeginHorizontal();
            _outputDirectory = EditorGUILayout.TextField("Generated Audio Path", _outputDirectory);
            if (GUILayout.Button("Browse", GUILayout.Width(70)))
            {
                string path = EditorUtility.OpenFolderPanel("Select Output Directory", "Assets", "");
                if (!string.IsNullOrEmpty(path))
                {
                    if (path.StartsWith(Application.dataPath))
                    {
                        _outputDirectory = "Assets" + path.Substring(Application.dataPath.Length);
                        EditorPrefs.SetString("HypAudio_OutputDir", _outputDirectory);
                    }
                }
            }
            EditorGUILayout.EndHorizontal();

            HypAudioEditorUtils.EndCard();

            EditorGUILayout.Space(6);
            HypAudioEditorUtils.BeginCard("Ecosystem & Documentation");
            EditorGUILayout.LabelField("HYP Creative Suite by WebSpider Studios", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Pure-Rust & High-Performance Creative Ecosystem for Games and Studios.", EditorStyles.wordWrappedMiniLabel);

            EditorGUILayout.Space(4);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Open Documentation"))
            {
                Application.OpenURL("https://hypaudio.webspiderstudios.com");
            }
            if (GUILayout.Button("WebSpider Studios"))
            {
                Application.OpenURL("https://webspiderstudios.com");
            }
            EditorGUILayout.EndHorizontal();

            HypAudioEditorUtils.EndCard();
        }
        #endregion
    }
}
