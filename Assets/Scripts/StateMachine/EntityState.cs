using UnityEngine;

public abstract class EntityState
{
    protected StateMachine stateMachine;
    protected string animBoolName;
    protected Animator animator;
    protected Rigidbody2D rb;
    protected Entity_Stats stats;
    protected float stateTimer;
    protected bool triggerCalled;

    public EntityState(StateMachine stateMachine, string animBoolName)
    {
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;
    }
    public virtual void Enter()
    {
        // Debug.Log("I Enter: " + animBoolName);
        animator.SetBool(animBoolName, true);
        triggerCalled = false;
    }
    public virtual void Update()
    {
        // Debug.Log("I Update in: " + animBoolName);
        stateTimer -= Time.deltaTime;
        UpdateAnimationParameters();
    }
    public virtual void Exit()
    {
        animator.SetBool(animBoolName, false);
    }
    public void AnimationTrigger()
    {
        triggerCalled = true;
    }
    public virtual void UpdateAnimationParameters()
    {
        
    }

    public void SyncAttackSpeed()
    {
        float attackSpeed = stats.offense.attackSpeed.GetValue();
        animator.SetFloat("attackSpeedMultiplier", attackSpeed);
    }
}
