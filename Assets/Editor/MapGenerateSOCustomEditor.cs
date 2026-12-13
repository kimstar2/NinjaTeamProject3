using UnityEditor;

namespace _Members.KDH.Scripts.Map
{
    [CustomEditor(typeof(MapSettingSO))]
    public class MapGenerateSOCustomEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var randomSeed = serializedObject.FindProperty("useRandomSeed");
            var mapType = serializedObject.FindProperty("mapType");

            EditorGUILayout.PropertyField(serializedObject.FindProperty("mapType"));

            if (mapType.enumValueIndex == 0)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("minNodeSize"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("mapWidth"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("mapHeight"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("mapDepth"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("roadDepth"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("splitMinRatio"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("minRandomSize"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("maxRandomSize"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("useRandomSeed"));
            }
            else
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("bossMap"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("boss"));
            }

            if (!randomSeed.boolValue)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("seed"));
            }

            EditorGUILayout.PropertyField(serializedObject.FindProperty("mapTileData"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("mapEnemyData"));
            
            if (mapType.enumValueIndex == 0)
                EditorGUILayout.PropertyField(serializedObject.FindProperty("mapObstacleData"));

            serializedObject.ApplyModifiedProperties();
        }
    }
}
