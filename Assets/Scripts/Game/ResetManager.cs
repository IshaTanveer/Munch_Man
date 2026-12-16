using System.Collections.Generic;
using UnityEngine;

public class ResetManager : MonoBehaviour
{
    List<ResetableBehaviour> ObjectToReset = new();
    public void RegisterObjects(ResetableBehaviour resetableObject)
    {
        ObjectToReset.Add(resetableObject);
    }
}
