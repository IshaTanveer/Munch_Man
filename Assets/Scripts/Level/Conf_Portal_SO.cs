using UnityEngine;

[CreateAssetMenu(fileName = "Conf_Portal", menuName = "MunchMan/Configuration/Conf_Portal")]
public class Conf_Portal : ScriptableObject
{
    public Vector3 portal1;
    public Vector2Int portal1EntryDir;
    public Vector3 portal2;
    public Vector2Int portal2EntryDir;
}
