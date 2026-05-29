using PreparationTests.BoidsTests.BasicSwarm.Behaviours;
using UnityEditor;
using UnityEngine;

namespace PreparationTests.BoidsTests.BasicSwarm.Editors
{
    [CustomEditor(typeof(CompositeBehavior))]
    public class CompositeBehaviorEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            CompositeBehavior cb = (CompositeBehavior)target;

            EditorGUILayout.BeginHorizontal();
        
            if (GUILayout.Button("Add Behavior", GUILayout.Height(EditorGUIUtility.singleLineHeight)))
            {
                AddBehavior(cb);
                EditorUtility.SetDirty(cb);
            }

            if (cb.behaviors != null && cb.behaviors.Length > 0)
            {
                if (GUILayout.Button("Remove Me", GUILayout.Height(EditorGUIUtility.singleLineHeight)))
                {
                    RemoveBehavior(cb); 
                    EditorUtility.SetDirty(cb);
                }
            }

            EditorGUILayout.EndHorizontal();

            if (cb.behaviors == null || cb.behaviors.Length == 0)
            {
                EditorGUILayout.HelpBox("No behaviors in array.", MessageType.Warning);
            }
            else
            {
                EditorGUILayout.LabelField("Behaviors & Weights");

                EditorGUI.BeginChangeCheck();
                for (int i = 0; i < cb.behaviors.Length; i++)
                {
                    EditorGUILayout.BeginHorizontal();
                    cb.behaviors[i] = (FlockBehavior)EditorGUILayout.ObjectField(cb.behaviors[i], typeof(FlockBehavior), false);
                    cb.weights[i] = EditorGUILayout.FloatField(cb.weights[i]);
                    EditorGUILayout.EndHorizontal();
                }
                if (EditorGUI.EndChangeCheck())
                {
                    EditorUtility.SetDirty(cb);
                }
            }
        }

        void AddBehavior(CompositeBehavior cb)
        {
            int oldCount = (cb.behaviors != null) ? cb.behaviors.Length : 0;
            FlockBehavior[] newBehaviors = new FlockBehavior[oldCount + 1];
            float[] newWeights = new float[oldCount + 1];

            for (int i = 0; i < oldCount; i++)
            {
                newBehaviors[i] = cb.behaviors[i];
                newWeights[i] = cb.weights[i];
            }

            newWeights[oldCount] = 1f;
            cb.behaviors = newBehaviors;
            cb.weights = newWeights;
        }

        void RemoveBehavior(CompositeBehavior cb)
        {
            if (cb.behaviors == null || cb.behaviors.Length == 0)
                return;

            int oldCount = cb.behaviors.Length;
            if (oldCount == 1)
            {
                cb.behaviors = null;
                cb.weights = null;
                return;
            }

            FlockBehavior[] newBehaviors = new FlockBehavior[oldCount - 1];
            float[] newWeights = new float[oldCount - 1];

            for (int i = 0; i < oldCount - 1; i++)
            {
                newBehaviors[i] = cb.behaviors[i];
                newWeights[i] = cb.weights[i];
            }

            cb.behaviors = newBehaviors;
            cb.weights = newWeights;
        }
    }
}
