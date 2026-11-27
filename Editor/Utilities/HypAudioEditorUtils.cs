using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace HypAudio.Editor
{
    /// <summary>
    /// Shared Editor utility functions for HYP Audio:
    /// GUI styling, path resolution, and Editor audio playback.
    /// </summary>
    public static class HypAudioEditorUtils
    {
        private static GUIStyle _headerStyle;
        private static GUIStyle _subHeaderStyle;
        private static GUIStyle _cardStyle;
        private static GUIStyle _tabButtonStyle;
        private static GUIStyle _activeTabButtonStyle;
        private static GUIStyle _accentButtonStyle;
        private static Texture2D _logoTexture;

        public static readonly Color PrimaryBlue = new Color(0.23f, 0.51f, 0.96f); // #3B82F6
        public static readonly Color AccentIndigo = new Color(0.39f, 0.40f, 0.95f); // #6366F1
        public static readonly Color DarkBackground = new Color(0.12f, 0.13f, 0.16f);
        public static readonly Color CardBackground = new Color(0.16f, 0.18f, 0.22f);
        public static readonly Color BorderColor = new Color(0.24f, 0.27f, 0.33f);

        public static Texture2D LogoTexture
        {
            get
            {
                if (_logoTexture == null)
                {
                    string logoPath = FindAssetPath("hypaudio-logo.png");
                    if (!string.IsNullOrEmpty(logoPath))
                    {
                        _logoTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(logoPath);
                    }
                }
                return _logoTexture;
            }
        }

        public static GUIStyle HeaderStyle
        {
            get
            {
                if (_headerStyle == null)
                {
                    _headerStyle = new GUIStyle(EditorStyles.boldLabel)
                    {
                        fontSize = 16,
                        normal = { textColor = Color.white }
                    };
                }
                return _headerStyle;
            }
        }

        public static GUIStyle SubHeaderStyle
        {
            get
            {
                if (_subHeaderStyle == null)
                {
                    _subHeaderStyle = new GUIStyle(EditorStyles.miniLabel)
                    {
                        fontSize = 11,
                        normal = { textColor = new Color(0.7f, 0.75f, 0.85f) }
                    };
                }
                return _subHeaderStyle;
            }
        }

        public static GUIStyle CardStyle
        {
            get
            {
                if (_cardStyle == null)
                {
                    _cardStyle = new GUIStyle(EditorStyles.helpBox)
                    {
                        padding = new RectOffset(12, 12, 10, 10),
                        margin = new RectOffset(0, 0, 4, 8)
                    };
                }
                return _cardStyle;
            }
        }

        public static GUIStyle AccentButtonStyle
        {
            get
            {
                if (_accentButtonStyle == null)
                {
                    _accentButtonStyle = new GUIStyle(GUI.skin.button)
                    {
                        fontStyle = FontStyle.Bold,
                        fontSize = 12,
                        fixedHeight = 32,
                        normal = { textColor = Color.white }
                    };
                }
                return _accentButtonStyle;
            }
        }

        /// <summary>
        /// Locates an asset by filename anywhere within Assets or Packages.
        /// </summary>
        public static string FindAssetPath(string filename)
        {
            string[] guids = AssetDatabase.FindAssets(Path.GetFileNameWithoutExtension(filename));
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileName(path).Equals(filename, StringComparison.OrdinalIgnoreCase))
                {
                    return path;
                }
            }
            return null;
        }

        /// <summary>
        /// Plays an AudioClip inside the Unity Editor without entering Play Mode.
        /// </summary>
        public static void PlayClipInEditor(AudioClip clip)
        {
            if (clip == null) return;

            try
            {
                Assembly unityEditorAssembly = typeof(AudioImporter).Assembly;
                Type audioUtilClass = unityEditorAssembly.GetType("UnityEditor.AudioUtil");
                if (audioUtilClass != null)
                {
                    MethodInfo method = audioUtilClass.GetMethod(
                        "PlayPreviewClip",
                        BindingFlags.Static | BindingFlags.Public,
                        null,
                        new[] { typeof(AudioClip), typeof(int), typeof(bool) },
                        null
                    );

                    if (method != null)
                    {
                        method.Invoke(null, new object[] { clip, 0, false });
                        return;
                    }
                }
            }
            catch (Exception)
            {
                // Fallback handled below
            }

            // Fallback: ephemeral in-editor audio emitter
            var previewGO = EditorUtility.CreateGameObjectWithHideFlags("HypAudio_PreviewSource", HideFlags.HideAndDontSave);
            var src = previewGO.AddComponent<AudioSource>();
            src.clip = clip;
            src.Play();
            EditorApplication.delayCall += () =>
            {
                if (previewGO != null)
                {
                    GameObject.DestroyImmediate(previewGO);
                }
            };
        }

        /// <summary>
        /// Stops preview audio playback in the Unity Editor.
        /// </summary>
        public static void StopAllClipsInEditor()
        {
            try
            {
                Assembly unityEditorAssembly = typeof(AudioImporter).Assembly;
                Type audioUtilClass = unityEditorAssembly.GetType("UnityEditor.AudioUtil");
                if (audioUtilClass != null)
                {
                    MethodInfo method = audioUtilClass.GetMethod(
                        "StopAllPreviewClips",
                        BindingFlags.Static | BindingFlags.Public
                    );

                    if (method != null)
                    {
                        method.Invoke(null, null);
                    }
                }
            }
            catch (Exception)
            {
                // Ignored
            }
        }

        /// <summary>
        /// Draws a modern branded banner header for HYP Audio.
        /// </summary>
        public static void DrawBannerHeader(string subtitle = "Professional Procedural Foley & Spatial Sound Suite")
        {
            EditorGUILayout.BeginVertical(EditorStyles.toolbar, GUILayout.Height(46));
            EditorGUILayout.BeginHorizontal();

            if (LogoTexture != null)
            {
                GUILayout.Label(LogoTexture, GUILayout.Width(34), GUILayout.Height(34));
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField("HYP AUDIO STUDIO", HeaderStyle);
            EditorGUILayout.LabelField(subtitle, SubHeaderStyle);
            EditorGUILayout.EndVertical();

            GUILayout.FlexibleSpace();

            GUI.color = new Color(0.2f, 0.8f, 0.4f);
            GUILayout.Label("PRO v1.0.0", EditorStyles.boldLabel);
            GUI.color = Color.white;

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();

            // Colored accent line
            Rect rect = GUILayoutUtility.GetRect(1f, 3f);
            EditorGUI.DrawRect(rect, PrimaryBlue);
            EditorGUILayout.Space(4);
        }

        /// <summary>
        /// Draws a styled section card with a title.
        /// </summary>
        public static void BeginCard(string title)
        {
            EditorGUILayout.BeginVertical(CardStyle);
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            EditorGUILayout.Space(2);
        }

        public static void EndCard()
        {
            EditorGUILayout.EndVertical();
        }
    }
}
