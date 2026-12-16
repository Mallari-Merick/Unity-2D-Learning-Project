using UnityEngine;

public class Player_WallSlideState : PlayerState
{
    public Player_WallSlideState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    public override void Update()
    {
        base.Update();
        HandleWallSlide();
        
        if(inputActions.Player.Jump.WasPressedThisFrame())
            stateMachine.ChangeState(player.wallJumpState);

        if (!player.wallDetected)
            stateMachine.ChangeState(player.fallState);
        if (player.isGrounded)
        {
            stateMachine.ChangeState(player.idleState);
            if(player.facingDir != player.moveVector.x)
                player.Flip();
        }
    }
    void HandleWallSlide()
    {
        if(player.moveVector.y < 0)
            player.SetVelocity(player.moveVector.x ,rb.linearVelocity.y);
        else
            player.SetVelocity(player.moveVector.x ,rb.linearVelocity.y * player.wallSlideSpeedMultiplier);
    }
}
