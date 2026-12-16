using UnityEngine;

public class Enemy_DeadState : EnemyState
{
    Collider2D col;
    Enemy_Health enemyHealth;
    public Enemy_DeadState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
        col = enemy.GetComponent<Collider2D>();
        enemyHealth = enemy.GetComponent<Enemy_Health>();
    }
    public override void Enter()
    {
        animator.enabled = false;
        col.enabled = false;
        rb.constraints = RigidbodyConstraints2D.None;
        rb.angularVelocity = Random.Range(-200f, 200f);

        rb.gravityScale = 8;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, enemyHealth.deathHeight);

        stateMachine.SwitchOffStateMachine();
    }
}
