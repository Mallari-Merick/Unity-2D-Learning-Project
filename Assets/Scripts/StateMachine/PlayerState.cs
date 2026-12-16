using UnityEngine;

public abstract class PlayerState : EntityState
{
    protected Player player;
    protected PlayerInputSet inputActions;

    public PlayerState(Player player, StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.player = player;

        animator = player.animator;
        rb = player.rb;
        inputActions = player.inputActions;
        stats = player.stats;
    }
    public override void Update()
    {
        base.Update();

        if(inputActions.Player.Dash.WasPressedThisFrame() && CanDash())
            stateMachine.ChangeState(player.dashState);
    }
    bool CanDash()
    {
        if(player.wallDetected)
            return false;
        if(stateMachine.currentState == player.dashState)
            return false;
        return true;
    }
    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();
        animator.SetFloat("yVelocity", rb.linearVelocity.y);
    }
}
