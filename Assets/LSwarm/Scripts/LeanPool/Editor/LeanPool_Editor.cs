using UnityEditor;
using UnityEngine;

namespace LSwarm.Scripts.LeanPool.Editor
{
	[CustomEditor(typeof(Scripts.LeanPool))]
	public class LeanPool_Editor : UnityEditor.Editor
	{
		[MenuItem("GameObject/Lean/Pool", false, 1)]
		public static void CreateLocalization()
		{
			var gameObject = new GameObject(typeof(Scripts.LeanPool).Name);
			
			UnityEditor.Undo.RegisterCreatedObjectUndo(gameObject, "Create Pool");
			
			gameObject.AddComponent<Scripts.LeanPool>();
			
			Selection.activeGameObject = gameObject;
		}
		
		// Draw the whole inspector
		public override void OnInspectorGUI()
		{
			var pool = (Scripts.LeanPool)target;
			
			EditorGUI.BeginChangeCheck();
			{
				EditorGUILayout.Separator();
				
				EditorGUILayout.PropertyField(serializedObject.FindProperty("Prefab"));
				
				EditorGUILayout.PropertyField(serializedObject.FindProperty("Preload"));
				
				EditorGUILayout.PropertyField(serializedObject.FindProperty("Capacity"));
				
				EditorGUILayout.PropertyField(serializedObject.FindProperty("Notification"));
				
				EditorGUILayout.Separator();
				
				EditorGUI.BeginDisabledGroup(true);
				{
					EditorGUILayout.IntField("Total", pool.Total);
					
					EditorGUILayout.IntField("Cached", pool.Cached);
				}
				EditorGUI.EndDisabledGroup();
			}
			if (EditorGUI.EndChangeCheck() == true)
			{
				EditorUtility.SetDirty(target);
			}
			
			serializedObject.ApplyModifiedProperties();
		}
	}
}