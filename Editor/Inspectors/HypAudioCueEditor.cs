using UnityEditor;
using UnityEngine;

namespace HypAudio.Editor
{
    [CustomEditor(typeof(HypAudioCue))]
    public class HypAudioCueEditor : UnityEditor.Editor
    {
        private HypAudioCue _cue;

        private void OnEnable()
        {
            _cue = (HypAudioCue)target;
        }

        public override void OnInspectorGUI()
        {
            HypAudioEditorUtils.DrawBannerHeader("Audio Cue Descriptor");

            serializedObject.Update();
            DrawDefaultInspector();
            serializedObject.ApplyModifiedProperties();

            EditorGUILayout.Space(8);
            HypAudioEditorUtils.BeginCard("Audition Controls");

            EditorGUILayout.BeginHorizontal();
            GUI.backgroundColor = HypAudioEditorUtils.PrimaryBlue;
            if (GUILayout.Button("▶ Play Variation", GUILayout.Height(30)))
            {
                AudioClip clip = _cue.GetNextClip();
                if (clip != null)
                {
                    HypAudioEditorUtils.PlayClipInEditor(clip);
                }
            }
            GUI.backgroundColor = Color.white;

            if (GUILayout.Button("■ Stop", GUILayout.Width(70), GUILayout.Height(30)))
            {
                HypAudioEditorUtils.StopAllClipsInEditor();
            }
            EditorGUILayout.EndHorizontal();

            HypAudioEditorUtils.EndCard();
        }
    }
}
