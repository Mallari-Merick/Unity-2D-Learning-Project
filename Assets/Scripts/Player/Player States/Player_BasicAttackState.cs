using UnityEngine;

public class Player_BasicAttackState : PlayerState
{
    float attackVelocityTimer;
    float lastTimeAttacked;
    
    bool comboAttackQueued;
    int attackDir;
    int comboIndex = 1;
    int comboLimit = 3;
    const int StartingComboIndex = 1; // Start combo index with number 1, this parameter is used at the animator.
    public Player_BasicAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        if(comboLimit != player.attackVelocity.Length)
            comboLimit = player.attackVelocity.Length;
    }
    public override void Enter()
    {
        base.Enter();
        comboAttackQueued = false;
        ResetComboIndexIfNeeded();
        SyncAttackSpeed();

        attackDir = player.moveVector.x != 0 ? (int)player.moveVector.x : player.facingDir;

        animator.SetInteger("basicAttackIndex", comboIndex);
        ApplyAttackVelocity();
    }
    public override void Update()
    {
        base.Update();
        HandleAttack();
        if(inputActions.Player.CounterAttack.WasPressedThisFrame())
            stateMachine.ChangeState(player.counterAttackState);
        if(inputActions.Player.Attack.WasPressedThisFrame())
            QueueNextAttack();
        if (triggerCalled)
        {
            HandleStateExit();
        }
    }
    public override void Exit()
    {
        base.Exit();
        comboIndex++;
        lastTimeAttacked = Time.time;
    }
    void HandleStateExit()
    {
        if (comboAttackQueued)
        {
            animator.SetBool(animBoolName, false);
            player.EnterAttackStateWithDelay();
        }
        else
            stateMachine.ChangeState(player.idleState);
    }
    void QueueNextAttack()
    {
        if(comboIndex < comboLimit)
            comboAttackQueued = true;
    }
    void HandleAttack()
    {
        attackVelocityTimer -= Time.deltaTime;

        if(attackVelocityTimer < 0)
            player.SetVelocity(0,rb.linearVelocity.y);
    }
    void ApplyAttackVelocity()
    {
        Vector2 attackVelocity = player.attackVelocity[comboIndex - 1]; //-1 because the starting index of the basic attack is 1. But the index on the Player component is 0.
        attackVelocityTimer = player.attackVelocityDuration;
        player.SetVelocity(attackVelocity.x * attackDir, attackVelocity.y);
    }
    void ResetComboIndexIfNeeded()
    {
        if(Time.time > lastTimeAttacked + player.comboResetTime)
            comboIndex = StartingComboIndex;

        if (comboIndex > comboLimit)
            comboIndex = StartingComboIndex;
    }
}