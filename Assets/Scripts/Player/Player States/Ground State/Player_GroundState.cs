using UnityEngine;

public class Player_GroundState : PlayerState
{
    public Player_GroundState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    public override void Update()
    {
        base.Update();
        if(rb.linearVelocity.y < 0 && !player.isGrounded)
            stateMachine.ChangeState(player.fallState);
        if(inputActions.Player.Jump.WasPressedThisFrame())
            stateMachine.ChangeState(player.jumpState);
        if(inputActions.Player.Attack.WasPressedThisFrame())
            stateMachine.ChangeState(player.basicAttackState);
        if(inputActions.Player.CounterAttack.WasPressedThisFrame())
            stateMachine.ChangeState(player.counterAttackState);
    }
}
