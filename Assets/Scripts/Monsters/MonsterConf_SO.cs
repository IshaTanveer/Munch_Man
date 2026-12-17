using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "MonsterConf_SO", menuName = "MunchMan/Configuration/MonsterConf_SO")]
public class MonsterConf_SO : ScriptableObject
{
    public Vector3 SpawnPosition;
    public List<Vector3> ChamberPts;
    public Color MonsterColor;
    public Vector3 scatterPosition;
    public Vector2 ChasePos;
}
