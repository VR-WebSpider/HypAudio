using UnityEditor;
using UnityEngine;

namespace HypAudio.Editor
{
    [CustomEditor(typeof(HypSpatialZone))]
    public class HypSpatialZoneEditor : UnityEditor.Editor
    {
        private HypSpatialZone _zone;

        private void OnEnable()
        {
            _zone = (HypSpatialZone)target;
        }

        public override void OnInspectorGUI()
        {
            HypAudioEditorUtils.DrawBannerHeader("Spatial Acoustic Zone");
            DrawDefaultInspector();
        }

        private void OnSceneGUI()
        {
            if (_zone == null) return;

            Transform t = _zone.transform;

            if (_zone.Shape == HypZoneShape.Box)
            {
                Handles.color = HypAudioEditorUtils.PrimaryBlue;
                Vector3 currentSize = _zone.BoxSize;
                EditorGUI.BeginChangeCheck();
                Vector3 newSize = Handles.DoScaleHandle(currentSize, t.position, t.rotation, HandleUtility.GetHandleSize(t.position));
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(_zone, "Resize Spatial Zone");
                    var prop = serializedObject.FindProperty("_boxSize");
                    if (prop != null)
                    {
                        prop.vector3Value = new Vector3(Mathf.Max(0.5f, newSize.x), Mathf.Max(0.5f, newSize.y), Mathf.Max(0.5f, newSize.z));
                        serializedObject.ApplyModifiedProperties();
                    }
                }
            }
            else
            {
                Handles.color = HypAudioEditorUtils.PrimaryBlue;
                EditorGUI.BeginChangeCheck();
                float newRadius = Handles.RadiusHandle(t.rotation, t.position, _zone.SphereRadius);
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(_zone, "Resize Spatial Zone Radius");
                    var prop = serializedObject.FindProperty("_sphereRadius");
                    if (prop != null)
                    {
                        prop.floatValue = Mathf.Max(0.5f, newRadius);
                        serializedObject.ApplyModifiedProperties();
                    }
                }
            }
        }
    }
}
