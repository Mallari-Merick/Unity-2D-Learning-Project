using UnityEngine;

public class Enemy_Health : Entity_Health
{
    Enemy enemy;
    public float deathHeight;
    protected override void Awake()
    {
        base.Awake();
        enemy = GetComponent<Enemy>();
    }
    public override bool TakeDamage(float damage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        bool wasHit = base.TakeDamage(damage, elementalDamage, element, damageDealer);
        if(!wasHit)
            return false;

        if(damageDealer.CompareTag("Player"))
            enemy.TryEnterBattleState(damageDealer);
        return true;
    }
}
