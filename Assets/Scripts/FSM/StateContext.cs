using UnityEngine;
using System.Collections.Generic;
public class StateContext
{
    public LevelManager levelManager;
    public Vector2 currentPatrolPoint;
    public float timer;
    //Scared stuff here
    public bool ScaredTimeout = false;
    //eaten state stuff
    public List <Vector3> ChamberPts;
    public Vector3 currentPos;
    public int currentPosIndex = 0;
    public int numOfChamberPts = 0;
    public StateContext(LevelManager levelManager)
    {
        this.levelManager = levelManager;
    }
}