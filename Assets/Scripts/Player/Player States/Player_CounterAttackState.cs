using UnityEngine;

public class Player_CounterAttackState : PlayerState
{
    Player_Combat combat;
    bool counteredSomebody;
    public Player_CounterAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        combat = player.GetComponent<Player_Combat>();
    }
    public override void Enter()
    {
        base.Enter();

        stateTimer = combat.GetCounterRecoveryDuration();
        counteredSomebody = combat.CounterAttackPerformed();

        animator.SetBool("counterAttackPerformed", counteredSomebody);
    }
    public override void Update()
    {
        base.Update();
        if(triggerCalled)
            stateMachine.ChangeState(player.idleState);

        if(stateTimer < 0 && !counteredSomebody)
            stateMachine.ChangeState(player.idleState);
    }
}
