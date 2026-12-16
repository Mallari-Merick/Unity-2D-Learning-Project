using UnityEngine;

public class Enemy_BattleState : EnemyState
{
    Transform player;
    float lastTimeWasInBattle;
    public Enemy_BattleState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();

        UpdateBattleTimer();

        if(player == null)
            player = enemy.GetPlayerReference();

        if(ShouldRetreat())
        {
            rb.linearVelocity = new Vector2(
                enemy.retreatVelocity.x * -DirectionToPlayer(),
                enemy.retreatVelocity.y
            );
            enemy.HandleFlip(DirectionToPlayer());
        }
    }
    public override void Update()
    {
        base.Update();
        if(enemy.PlayerDetected())
            UpdateBattleTimer();
        if(BattleTimeIsOver())
            stateMachine.ChangeState(enemy.idleState);
        if(WithinAttackRange() && enemy.PlayerDetected())
            stateMachine.ChangeState(enemy.attackState);
        else
            enemy.SetVelocity(enemy.battleMoveSpeed * DirectionToPlayer(), rb.linearVelocity.y);
    }
    void UpdateBattleTimer() => lastTimeWasInBattle = Time.time;
    bool BattleTimeIsOver() => Time.time > lastTimeWasInBattle + enemy.battleTimeDuration;
    bool WithinAttackRange() => DistanceToPlayer() < enemy.attackDistance;
    bool ShouldRetreat() => DistanceToPlayer() < enemy.minRetreatDistance;
    float DistanceToPlayer()
    {
        if(player == null)
            return float.MaxValue;
        return Mathf.Abs(player.position.x - enemy.transform.position.x);
    }
    int DirectionToPlayer()
    {
        if(player == null)
            return 0;
        return player.position.x > enemy.transform.position.x ? 1 : -1;
    }
}
