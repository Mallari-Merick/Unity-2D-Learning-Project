using UnityEngine;

public class Player_JumpState : Player_AiredState
{
    public Player_JumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, player.jumpHeight);
    }
    public override void Update()
    {
        base.Update();
        if(rb.linearVelocity.y == 0) //Temporary bandaid solution for jumping "in-place"
            stateMachine.ChangeState(player.idleState);
        if(rb.linearVelocity.y < 0 && stateMachine.currentState != player.jumpAttackState)
            stateMachine.ChangeState(player.fallState);
    }
}
