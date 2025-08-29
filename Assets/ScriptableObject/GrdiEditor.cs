using UnityEngine;
using UnityEditor;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Mono.Cecil;
using System;
public class GrdiEditor :EditorWindow
{
    public ObstacleGrid obsgrid;
    [MenuItem("Tools/Obstacle Editor")]
    public static void ShowWindow()
    {
        GetWindow<GrdiEditor>("Grid Manager");
    }
    private void OnGUI()
    {
        obsgrid = (ObstacleGrid)EditorGUILayout.ObjectField(
             "Obstacle Data Asset",
             obsgrid,
             typeof(ObstacleGrid),
             false);
        for (int i = 0; i < 10; i++)
        {
            EditorGUILayout.BeginHorizontal();
            for (int j = 0; j < 10; j++)
            {
                int index = i * 10 + j;
                bool isBlocked = obsgrid.togglebool[index];
                bool newIsBlocked = EditorGUILayout.Toggle(isBlocked);

                if (newIsBlocked != isBlocked)
                {

                    obsgrid.togglebool[index] = newIsBlocked;

                    EditorUtility.SetDirty(obsgrid);
                }
               
            }
            EditorGUILayout.EndHorizontal();
        }
    }
}
