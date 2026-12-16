using UnityEngine;

public class Player_AiredState : PlayerState
{
    public Player_AiredState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    public override void Update()
    {
        base.Update();
        if(player.moveVector.x != 0)
            player.SetVelocity(player.moveVector.x * (player.moveSpeed * player.inAirMoveSpeedMultiplier), rb.linearVelocity.y);
        if(inputActions.Player.Attack.WasPressedThisFrame())
            stateMachine.ChangeState(player.jumpAttackState);
    }
}
