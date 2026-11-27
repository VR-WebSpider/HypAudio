using UnityEditor;
using UnityEngine;

namespace HypAudio.Editor
{
    [CustomEditor(typeof(HypAudioSource))]
    public class HypAudioSourceEditor : UnityEditor.Editor
    {
        private HypAudioSource _source;
        private HypAudioCue _testCue;

        private void OnEnable()
        {
            _source = (HypAudioSource)target;
        }

        public override void OnInspectorGUI()
        {
            HypAudioEditorUtils.DrawBannerHeader("Managed Audio Emitter");

            DrawDefaultInspector();

            EditorGUILayout.Space(8);
            HypAudioEditorUtils.BeginCard("Test Playback");
            _testCue = (HypAudioCue)EditorGUILayout.ObjectField("Test Cue", _testCue, typeof(HypAudioCue), false);

            EditorGUILayout.BeginHorizontal();
            GUI.enabled = _testCue != null;
            if (GUILayout.Button("Play Cue"))
            {
                _source.Play(_testCue);
            }
            GUI.enabled = true;

            if (GUILayout.Button("Stop"))
            {
                _source.Source.Stop();
            }
            EditorGUILayout.EndHorizontal();

            HypAudioEditorUtils.EndCard();
        }
    }
}
