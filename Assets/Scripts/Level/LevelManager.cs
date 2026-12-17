using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class LevelManager : ResetableBehaviour
{
    [SerializeField] private Conf_Portal conf_Portal;
    [SerializeField] private Conf_Cookie conf_Cookie;
    [SerializeField] private GameObject portalPrefab;
    public bool isScared; //temporary variable to check if the monster is scared or not
    [SerializeField] private MonsterLevelState currentState = MonsterLevelState.Scatter;
    [SerializeField] private MonsterLevelState lastState = MonsterLevelState.Scatter;
    [SerializeField] private float ScatterTime = 10.0f;
    [SerializeField] private float ChaseTime = 20.0f;
    [SerializeField] private float scaredTime = 10.0f;
    public float ScaredTime => scaredTime;
    public Conf_Portal Conf_Portal => conf_Portal;
    public Conf_Cookie Conf_Cookie => conf_Cookie;
    public void ResetScatterTimer() => ScatterTime = 10.0f;
    public void ResetChaseTimer() => ChaseTime = 20.0f;
    public void ResetScaredTimer() => scaredTime = 10.0f;
    public void DecreaseScatterTimer() => ScatterTime -= Time.deltaTime;
    public void DecreaseChaseTimer() => ChaseTime -= Time.deltaTime;
    public void DecreaseScaredTimer() => scaredTime -= Time.deltaTime;
    public MonsterLevelState CurrentState => currentState;
    void OnEnable()
    {
        GameEvents.OnSuperCookieEaten += SetToScared;
    }
    void OnDisable()
    {
        GameEvents.OnSuperCookieEaten -= SetToScared;
    }
    void Start()
    {
        CreatePortal();
    }
    void Update()
    {
        StateChange();
        if(currentState == MonsterLevelState.Chase)
        {
            DecreaseChaseTimer();
        }
        if(currentState == MonsterLevelState.Scatter)
        {
            DecreaseScatterTimer();
        }
        if(currentState == MonsterLevelState.Scared)
        {
            DecreaseScaredTimer();
        }
    }
    void StateChange()
    {
        if(currentState == MonsterLevelState.Scatter && ScatterTime <= 0)
        {
            currentState = MonsterLevelState.Chase;
            lastState = MonsterLevelState.Chase;
            ResetScatterTimer();
            return;
        }
        if(currentState == MonsterLevelState.Chase && ChaseTime <= 0)
        {
            currentState = MonsterLevelState.Scatter;
            lastState = MonsterLevelState.Scatter;
            ResetChaseTimer();
            return;
        }
        if (isScared)
        {
            currentState = MonsterLevelState.Scared;
        }
        if(currentState == MonsterLevelState.Scared && ScaredTime <= 0)
        {
            ResetScaredTimer();
            currentState = lastState;
            isScared = false;
        }
    }
    private void CreatePortal()
    {
        Vector3 portal1 = conf_Portal.portal1;
        Vector2Int portal1EntryDir = conf_Portal.portal1EntryDir;
        PortalCreation(portal1, portal1EntryDir);

        Vector3 portal2 = conf_Portal.portal2;
        Vector2Int portal2EntryDir = conf_Portal.portal2EntryDir;
        PortalCreation(portal2, portal2EntryDir);
    }

    private void PortalCreation(Vector3 portal, Vector2Int portalEntryDir)
    {
        GameObject portalGO = Instantiate(portalPrefab, portal, Quaternion.identity);
        portalGO.GetComponent<Portal>().EntryDirOther = portalEntryDir;
        portalGO.transform.parent = this.transform;
    }
    private void SetToScared()
    {
        //currentState = MonsterLevelState.Scared;
        if (currentState != MonsterLevelState.Scared)
        lastState = currentState;   // remember where to return to
        currentState = MonsterLevelState.Scared;
        ResetScaredTimer();
    }

    public override void Reset()
    {
        currentState = MonsterLevelState.Scatter;
        lastState = MonsterLevelState.Scatter;
        ResetChaseTimer();
        ResetScaredTimer();
        ResetScatterTimer();
    }
}
public enum MonsterLevelState {Scatter, Chase, Scared}
