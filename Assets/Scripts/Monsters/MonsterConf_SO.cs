using UnityEngine;

[CreateAssetMenu(fileName = "MonsterConf_SO", menuName = "MunchMan/Configuration/MonsterConf_SO")]
public class MonsterConf_SO : ScriptableObject
{
    public Color MonsterColor;
    public Vector3 scatterPosition;
    public Vector2 ChasePos;
}
