using UnityEngine;

public class MonsterAnimator : MonoBehaviour
{
    Animator animator;
    MonsterController monsterController;
    void OnEnable()
    {
        monsterController.OnDirectionChanged += HandleDirectionState;
    }
    void OnDisable()
    {
        monsterController.OnDirectionChanged -= HandleDirectionState;
    }
    void Awake()
    {
        animator = GetComponent<Animator>();
        monsterController = GetComponent<MonsterController>();
    }
    public void HandleDirectionState(Vector2 dir)
    {
        animator.SetInteger("MoveX", (int)dir.x);
        animator.SetInteger("MoveY", (int)dir.y);
    }
    public void HandleDefaultState(bool isDefault)
    {
        animator.SetBool("IsDefault", isDefault);
    }
    public void HandleEatenState(bool isEaten)
    {
        animator.SetBool("IsEaten", isEaten);
    }
    public void HandleScaredState(bool isScared)
    {
        animator.SetBool("IsScared", isScared);
    }
    public void EnterScaredState()
    {
        HandleScaredState(true);
        animator.SetTrigger("ScaredTime");
    }
    public void ExitScaredState()
    {
        HandleScaredState(false);
    }
    public void SetScaredTimeout(){
        animator.SetTrigger("ScaredTimeout");
    }
    public void ClearScaredTimeout()
    {
        animator.ResetTrigger("ScaredTimeout");
        animator.SetTrigger("ScaredTime");
    }
}
