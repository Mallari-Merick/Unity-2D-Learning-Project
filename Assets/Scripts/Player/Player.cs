using System;
using System.Collections;
using UnityEngine;

public class Player : Entity
{
    public static event Action OnPlayerDeath;
    public PlayerInputSet inputActions{get; private set;}
    // Player Ground States
    public Player_IdleState idleState {get; private set;}
    public Player_MoveState moveState {get; private set;}
    public Player_BasicAttackState basicAttackState {get; private set;}
    public Player_JumpAttackState jumpAttackState {get; private set;}
    // Player Aired States
    public Player_JumpState jumpState {get; private set;}
    public Player_FallState fallState {get; private set;}
    // Independent States
    public Player_WallSlideState wallSlideState {get; private set;}
    public Player_WallJumpState wallJumpState {get; private set;}
    public Player_DashState dashState {get; private set;}
    public Player_DeadState deadState {get; private set;}
    public Player_CounterAttackState counterAttackState {get; private set;}

    [Header("Attack Details")]
    public Vector2[] attackVelocity; //The angle of the "lunges" when we attack.
    public Vector2 jumpAttackVelocity;
    public float attackVelocityDuration =.1f;
    public float comboResetTime = 1f;
    Coroutine queuedAttackCo;
    [Header("Movement Details")]
    public float moveSpeed;
    public float jumpHeight;
    public Vector2 wallJumpDir; // The angle at which the character wall jumps from
    [Range(0,1)]
    public float wallSlideSpeedMultiplier;
    [Range(0,1)]
    public float inAirMoveSpeedMultiplier;
    [Space]
    public float dashDuration = .25f;
    public float dashSpeed = 20;
    public int defaultLayer;
    public int invincibleLayer;

    public Vector2 moveVector {get; private set;}

    protected override void Awake()
    {
        base.Awake();
        inputActions = new PlayerInputSet();
        // Grounded States
        idleState = new Player_IdleState(this, stateMachine, "idle");
        moveState = new Player_MoveState(this, stateMachine, "move");
        
        // Aired States
        jumpState = new Player_JumpState(this, stateMachine, "jumpFall");
        fallState = new Player_FallState(this, stateMachine, "jumpFall");

        wallSlideState = new Player_WallSlideState(this, stateMachine, "wallSlide");
        wallJumpState = new Player_WallJumpState(this, stateMachine, "jumpFall");
        dashState = new Player_DashState(this, stateMachine, "dash");
        basicAttackState = new Player_BasicAttackState(this, stateMachine, "basicAttack");
        jumpAttackState = new Player_JumpAttackState(this,stateMachine, "jumpAttack");
        deadState = new Player_DeadState(this, stateMachine, "dead");
        counterAttackState = new Player_CounterAttackState(this, stateMachine, "counterAttack");

        defaultLayer = gameObject.layer;
        invincibleLayer = LayerMask.NameToLayer("Invincible");
    }
    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }
    protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        float originalMoveSpeed = moveSpeed;
        float originalJumpHeight = jumpHeight;
        float originalAnimSpeed = animator.speed;
        Vector2 originalWallJumpDir = wallJumpDir;
        Vector2 originalJumpAttack = jumpAttackVelocity;
        Vector2[] originalAttackVelocity = new Vector2[attackVelocity.Length];
        Array.Copy(attackVelocity, originalAttackVelocity, attackVelocity.Length);

        float speedMultiplier = 1 - slowMultiplier;

        moveSpeed *= speedMultiplier;
        jumpHeight *= speedMultiplier;
        animator.speed *= speedMultiplier;
        wallJumpDir *= speedMultiplier;
        jumpAttackVelocity *= speedMultiplier;
        
        for(int i =0; i <attackVelocity.Length; i++)
        {
            attackVelocity[i] *= speedMultiplier;
        }

        yield return new WaitForSeconds(duration);

        moveSpeed = originalMoveSpeed;
        jumpHeight = originalJumpHeight;
        animator.speed = originalAnimSpeed;
        wallJumpDir =originalWallJumpDir;
        jumpAttackVelocity = originalJumpAttack;

        for(int i = 0; i< attackVelocity.Length ; i++)
        {
            attackVelocity[i] *= originalAttackVelocity[i];
        }
    }
    void OnEnable()
    {
        inputActions.Enable();
        inputActions.Player.Movement.performed += context => moveVector = context.ReadValue<Vector2>();
        inputActions.Player.Movement.canceled += context => moveVector = Vector2.zero;
    }
    void OnDisable()
    {
        inputActions.Disable();
    }
    public void SetInvincible(bool invincible) => gameObject.layer = invincible ? invincibleLayer : defaultLayer;
    public override void EntityDeath()
    {
        base.EntityDeath();

        OnPlayerDeath?.Invoke();
        stateMachine.ChangeState(deadState);
    }
    public void EnterAttackStateWithDelay()
    {
        if(queuedAttackCo != null)
            StopCoroutine(queuedAttackCo);
        queuedAttackCo = StartCoroutine(EnterAttackStateWithDelayCo());
    }
    IEnumerator EnterAttackStateWithDelayCo()
    {
        yield return new WaitForEndOfFrame();
        stateMachine.ChangeState(basicAttackState);
    }
}
