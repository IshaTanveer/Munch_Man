using UnityEngine;
using System;

public class MonsterController : ResetableBehaviour, IPortable
{
    public event Action<Vector2> OnDirectionChanged;
    Vector2 currentTarget;
    [SerializeField] private Transform player;
    Vector2 currentDirection;
    [SerializeField] float speed  = 3.0f;
    //[SerializeField] Transform targetTransform;
    [SerializeField] float chaseDistanceThreshold = 10.0f;
    [SerializeField] float chaseTimer = 20.0f;
    Vector2 finalTarget;
    [SerializeField] MonsterConf_SO monsterConf;
    GridManager gridManager;
    LevelManager levelManager;
    public MonsterConf_SO MonsterConf => monsterConf;
    public bool IsEaten {get; set;}
    public float ChaseDistanceThreshold {
        get => chaseDistanceThreshold;
        set => chaseDistanceThreshold = value;
    }
    public float ChaseTimer {
        get => chaseTimer;
        set => chaseTimer = value;
    }
    public Vector2 CurrentTarget {
        get => currentTarget;
        set => currentTarget = value;
    }
    public Vector2 CurrentDirection {
        get => currentDirection;
        set {
            currentDirection = value;
            OnDirectionChanged?.Invoke(currentDirection);
        }
    }
    public Vector2 FinalTarget
    {
        get => finalTarget;
        set => finalTarget = gridManager.GetCurrentCellPosition(value);
    }
    public Transform Player =>  player;
    public GetNextTarget GetNextIntermediateTarget { get; set; }
    void Start()
    {
        levelManager =  GameObject.FindWithTag("LevelManager").GetComponent<LevelManager>();
        gridManager = GridManager.Instance;
        FinalTarget = gridManager.GetNonWalkablePos();
        GetNextIntermediateTarget = MonsterAINavigation.GetNextDefaultTarget;
        GetIntermediateTarget(transform.position, finalTarget);
    }
    void Update()
    {
        if(MonsterAINavigation.HasReachedTargetCellCenter(currentDirection, transform.position, currentTarget)) 
        {
            GetIntermediateTarget(transform.position, finalTarget);
        }
        Debug.DrawRay(transform.position, (Vector3)currentTarget - transform.position, Color.red); //drawing the line
        transform.position = Vector2.MoveTowards(transform.position, currentTarget, speed * Time.deltaTime); //simple move
    }
    public virtual void SetChaseTarget(){}
    void GetIntermediateTarget(Vector3 npcPosition, Vector3 finalTarget)
    {
        (Vector2 newDir, Vector3 newTarget) result = GetNextIntermediateTarget(currentDirection, npcPosition, finalTarget);
        
        CurrentDirection = result.newDir;
        currentTarget = result.newTarget;
    }

    public void Teleport(Vector3 portalPos, Vector2Int EntryDir)
    {
        Vector3 portal1 = gridManager.GetCurrentCellPosition(levelManager.Conf_Portal.portal1);
        Vector3 portal2 = gridManager.GetCurrentCellPosition(levelManager.Conf_Portal.portal2);
        portalPos = gridManager.GetCurrentCellPosition(portalPos);
        if (portalPos == portal1)
        {
            Vector3 cellNextToPortal1 = gridManager.GetNeighbourPosition(portal2, EntryDir);
            transform.position = cellNextToPortal1 + new Vector3(EntryDir.x, EntryDir.y, 0) * 0.2f;
            GetIntermediateTarget(transform.position, finalTarget);
        }
        if (portalPos == portal2)
        {
            Vector3 cellNextToPortal2 = gridManager.GetNeighbourPosition(portal1, EntryDir);
            transform.position = cellNextToPortal2 + new Vector3(EntryDir.x, EntryDir.y, 0) * 0.2f;
            GetIntermediateTarget(transform.position, finalTarget);
        }
    }

    public override void Reset()
    {
        transform.position = monsterConf.SpawnPosition;

        FinalTarget = gridManager.GetNonWalkablePos();
        GetNextIntermediateTarget = MonsterAINavigation.GetNextDefaultTarget;
        GetIntermediateTarget(transform.position, finalTarget);
    }
}