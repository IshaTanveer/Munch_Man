using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation.LowLevel;
using UnityEngine;

public class ResetManager : MonoBehaviour
{
    List<ResetableBehaviour> ObjectToReset = new();
    [SerializeField] float resetDealy = 3.0f;
    void OnEnable()
    {
        GameEvents.OnGameStart += InitializeGameStart;
        GameEvents.OnGameOver += StopAll;
        GameEvents.OnGameWon += StopAll;
        GameEvents.OnPlayerDead += InitializePlayerDeadReset;
        GameEvents.OnRestart += InitializeResetLevel;
    }
    void OnDisable()
    {
        GameEvents.OnGameStart -= InitializeGameStart;
        GameEvents.OnGameOver -= StopAll;
        GameEvents.OnGameWon -= StopAll;
        GameEvents.OnPlayerDead -= InitializePlayerDeadReset;
        GameEvents.OnRestart -= InitializeResetLevel;
    }
    public void RegisterObjects(ResetableBehaviour resetableObject)
    {
        ObjectToReset.Add(resetableObject);
    }
    void InitializeGameStart() {
        StartCoroutine(WaitForGameStart());
    }
    private IEnumerator WaitForGameStart()
    {
        yield return new WaitForSeconds(resetDealy);
        StartAll();
    }
    void InitializePlayerDeadReset(int lives)
    {
        StopAll();
        if(lives > 0) StartCoroutine(WaitForPlayerDeadReset());
    }
    private IEnumerator WaitForPlayerDeadReset()
    {
        yield return new WaitForSeconds(resetDealy);
        ResetOnPlayerDead();
    }
    void InitializeResetLevel()
    {
        StartCoroutine(WaitForResetLevel());
    }
    private IEnumerator WaitForResetLevel()
    {
        yield return new WaitForSeconds(resetDealy);
        ResetLevel();
    }
    void StartAll()
    {
        foreach (ResetableBehaviour startable in ObjectToReset)
        {
            if(startable == null) continue;
            startable.enabled = true;
        }
    }
    void StopAll()
    {
        foreach (ResetableBehaviour stopable in ObjectToReset)
        {
            if(stopable == null) continue;
            stopable.enabled = false;
        }
    }
    void ResetOnPlayerDead()
    {
        foreach (ResetableBehaviour resetable in ObjectToReset)
        {
            if(resetable == null) continue;
            if(resetable.GetType() == typeof(PlayerMovement)) resetable.Reset();
            resetable.enabled = true;
        }
    }
    void ResetLevel()
    {
        foreach (ResetableBehaviour resetable in ObjectToReset.ToList())
        {
            if(resetable == null) continue;
            resetable.Reset();
            resetable.LateReset();
        }
        foreach (ResetableBehaviour resetable in ObjectToReset)
        {
            if(resetable == null) continue;
            resetable.enabled = true;
        }
    }
}
