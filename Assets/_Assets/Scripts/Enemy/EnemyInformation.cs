using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class EnemyInformation : EnemyInformationBase
{
    public void Kill()
    {
        health.Value = 0;
    }
}

[CustomEditor(typeof(EnemyInformation))]
public class KillEnemy : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EnemyInformation enemyInformation = (EnemyInformation)target;

        EditorGUILayout.Space(8);
        if (GUILayout.Button("Kill Enemy (Test)"))
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("Chỉ bấm test khi đang ở chế độ Play!");
                return;
            }
            enemyInformation.Kill();
        }
    }
}
