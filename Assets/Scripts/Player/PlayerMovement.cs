using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : ResetableBehaviour, IPortable
{
    [SerializeField] float speed = 3.0f;
    private bool shouldMove = false;
    LevelManager levelManager;
    //Vector2 moveInput;
    Vector2 previousInputDir;
    Vector2 currentInputDir;
    Vector2 moveTarget;
    float playerSize;
    GridManager grid;
    [SerializeField] PlayerConf_SO playerConf;
    //public event Action<bool> OnMoveStateChanged;
    public event Action<Vector2> OnDirectionChanged;
    public Vector2 PlayerDirection => currentInputDir;
    public Vector2 CurrentInputDir
    {
        get => currentInputDir;
        set
        {
            currentInputDir = value;
            OnDirectionChanged?.Invoke(currentInputDir);
        }
    }
    void OnDisable()
    {
       OnDirectionChanged?.Invoke(Vector2.zero); 
    }
    void Start()
    {
        shouldMove = true;
        CurrentInputDir = Vector2.right;
        previousInputDir = Vector2.right;
        playerSize = GetComponent<SpriteRenderer>().bounds.size.x;
        grid = GridManager.Instance;
        levelManager =  GameObject.FindWithTag("LevelManager").GetComponent<LevelManager>();
    }
    void Update()
    {
        HandleMovement();
    }
    void HandleMovement()
    {
        if (!shouldMove) return;

        if (!grid.HasReachedCellCenter(previousInputDir, transform.position)) moveTarget = GetTarget(previousInputDir);
        else moveTarget = GetTarget(CurrentInputDir);
        Move();
    }

    private void Move()
    {
        Debug.DrawRay(transform.position, (Vector3)moveTarget - transform.position, Color.cyan);
        transform.position = Vector2.MoveTowards(transform.position, moveTarget, speed * Time.deltaTime);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if(context.phase == InputActionPhase.Started) { 
            //shouldMove = true; 
           // OnMoveStateChanged?.Invoke(true);
            return; 
        }
        if(context.phase == InputActionPhase.Canceled) { 
            //shouldMove = false; 
            //OnMoveStateChanged?.Invoke(false);
            return; 
        }
        Vector2 newDirection = context.ReadValue<Vector2>();
        if(!IsValidDirection(newDirection)) return;

        //fix for when oscillating, when player only needs to switch direction
        HandleDirectionsSwitch(newDirection);
        
    }
    void HandleDirectionsSwitch(Vector2 moveDir)
    {
        previousInputDir = CurrentInputDir;//turn
        CurrentInputDir = moveDir; //direction switch
        if (ShouldSwitchDirection())
        {
            previousInputDir = moveDir;
            CurrentInputDir = moveDir;
        }
    }
    bool ShouldSwitchDirection() //to find if it is a direction switch 
    {
        if(CurrentInputDir == previousInputDir) return false;
        if(Mathf.Abs(previousInputDir.x) != Mathf.Abs(CurrentInputDir.x) ||
           Mathf.Abs(previousInputDir.y) != Mathf.Abs(CurrentInputDir.y)) return false;
        return true;
    }
    bool IsValidDirection(Vector2 dir)
    {
        if(Math.Abs(dir.x) == 1 && Math.Abs(dir.y) == 0) return true;
        if(Math.Abs(dir.x) == 0 && Math.Abs(dir.y) == 1) return true;
        return false;
    }
    Vector3 GetTarget(Vector2 moveDir)
    {
        if(moveDir == Vector2.zero) return transform.position;
        if(grid.IsNeighbourCellWalkable(transform.position, moveDir))
        {
            return grid.GetNeighbourPosition(transform.position, moveDir);
        }
        return grid.GetCurrentCellPosition(transform.position);
    }

    public void Teleport(Vector3 portalPos, Vector2Int EntryDir)
    {
        Vector3 portal1 = grid.GetCurrentCellPosition(levelManager.Conf_Portal.portal1);
        Vector3 portal2 = grid.GetCurrentCellPosition(levelManager.Conf_Portal.portal2);
        portalPos = grid.GetCurrentCellPosition(portalPos);

        previousInputDir = EntryDir;
        CurrentInputDir = EntryDir;
        if (portalPos == portal1)
        {
            Vector3 cellNextToPortal1 = grid.GetNeighbourPosition(portal2, EntryDir);
            transform.position = cellNextToPortal1 + new Vector3(EntryDir.x, EntryDir.y, 0) * 0.1f;
            moveTarget = grid.GetNeighbourPosition(cellNextToPortal1, EntryDir);
        }
        if (portalPos == portal2)
        {
            Vector3 cellNextToPortal2 = grid.GetNeighbourPosition(portal1, EntryDir);
            transform.position = cellNextToPortal2 + new Vector3(EntryDir.x, EntryDir.y, 0) * 0.1f;
            moveTarget = grid.GetNeighbourPosition(cellNextToPortal2, EntryDir);
        }
    }

    public override void Reset()
    {
        transform.position = playerConf.SpawnPosition;

        shouldMove = true;
        CurrentInputDir = Vector2.right;
        previousInputDir = Vector2.right;
    }
}
