using UnityEditor;
using UnityEngine;
[CustomEditor(typeof(GameStateSimulator))]
public class GameStateEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        GameStateSimulator simulator = (GameStateSimulator)target;
        if(GUILayout.Button("Game Start"))
        {
            GameEvents.GameStart();
            UnityEngine.Debug.Log("Game Started!");
        }
        if(GUILayout.Button("Game Restart"))
        {
            GameEvents.GameRestart();
            Debug.Log("Game Restarted!");
        }
        if(GUILayout.Button("Game Over"))
        {
            GameEvents.GameOver();
            Debug.Log("Game Over!");
        }
        if(GUILayout.Button("Game Won"))
        {
            GameEvents.GameWon();
            Debug.Log("Game Won!");
        }
    }

}
