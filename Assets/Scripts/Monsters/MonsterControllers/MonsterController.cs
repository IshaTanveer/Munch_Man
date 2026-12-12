using UnityEngine;
using System;

public class MonsterController : MonoBehaviour{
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
}