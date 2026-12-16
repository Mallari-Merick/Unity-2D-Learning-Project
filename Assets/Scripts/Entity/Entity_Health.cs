using UnityEngine;
using UnityEngine.UI;

public class Entity_Health : MonoBehaviour, IDamageable
{
    Slider healthBar;
    Entity entity;
    Entity_Stats entityStats;
    Entity_VFX entityVfx;
    [SerializeField] protected float currentHealth;
    [SerializeField] protected bool isDead;
    [Header("Health Regen")]
    [SerializeField] float regenInterval = 1f;
    [SerializeField] bool canRegenerateHealth = true;
    [Header("On Damage Knockback")]
    [SerializeField] Vector2 knockbackPower = new Vector2(3f, 2.5f);
    [SerializeField] Vector2 heavyKnockbackPower = new Vector2(7f,7f);
    [SerializeField] float knockbackDuration = .2f;
    [SerializeField] float heavyKnockbackDuration = .5f;
    [Header("On Heavy Damage")]
    [SerializeField] float heavyDamageThreshold = .3f; // Percentage of damage taken to count as heavy damage.

    protected virtual void Awake()
    {
        entityVfx = GetComponent<Entity_VFX>();
        entity = GetComponent<Entity>();
        healthBar = GetComponentInChildren<Slider>();
        entityStats = GetComponent<Entity_Stats>();

        currentHealth = entityStats.GetMaxHealth();
        UpdateHealthBar();

        InvokeRepeating(nameof(RegenerateHealth), 0, regenInterval);
    }
    public virtual bool TakeDamage(float damage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        if (isDead)
            return false;
        if (AttackEvaded()) return false;
        float armorReductionMultiplier = CalculateArmorReduction(damageDealer);
        float physicalDamageTaken = CalculatePhysicalDamageMitigation(damage, armorReductionMultiplier);
        float elementalDamageTaken = CalculateElementalDamageMitigation(elementalDamage, element);

        InitiateKnockback(physicalDamageTaken, damageDealer);
        ReduceHealth(physicalDamageTaken + elementalDamageTaken);
        UpdateHealthBar();
        // Debug.Log("Elemental Damage Taken: " + elementalDamageTaken + " - element: " + element);
        return true;
    }
    float CalculateElementalDamageMitigation(float elementalDamage, ElementType element)
    {
        float resistance = entityStats.GetElementalResistance(element);
        float elementalDamageTaken = elementalDamage * (1 - resistance);
        return elementalDamageTaken;
    }
    float CalculateArmorReduction(Transform damageDealer)
    {
        Entity_Stats attackerStats = damageDealer.GetComponent<Entity_Stats>();
        float armorReductionMultiplier = attackerStats != null ? attackerStats.GetArmorReduction() : 0;
        return armorReductionMultiplier;
    }
    float CalculatePhysicalDamageMitigation(float damage, float armorReductionMultiplier)
    {
        float mitigation = entityStats.GetArmorMitigation(armorReductionMultiplier);
        float finalDamage = damage * (1 - mitigation);
        return finalDamage;
    }

    bool AttackEvaded() => Random.Range(0,100) < entityStats.GetEvasion();
    void RegenerateHealth()
    {
        if(!canRegenerateHealth) return;
        float regenAmount = entityStats.resources.healthRegen.GetValue();
        IncreaseHealth(regenAmount);
    }
    public void IncreaseHealth(float healAmount)
    {
        if(isDead) return;

        float newHealth = currentHealth + healAmount;
        float maxHealth = entityStats.GetMaxHealth();

        if(newHealth > maxHealth) currentHealth = maxHealth;
        else currentHealth = newHealth;
        UpdateHealthBar();
    }
    public void ReduceHealth(float damage)
    {
        entityVfx?.PlayOnDamageVfx();
        currentHealth -= damage;
        if(currentHealth <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;
        entity.EntityDeath();
    }
    void UpdateHealthBar()
    {
        if(healthBar == null) return;
        healthBar.value = currentHealth / entityStats.GetMaxHealth();
    }
    void InitiateKnockback(float damage, Transform damageDealer)
    {
        Vector2 knockback = CalculateKnockback(damage, damageDealer);
        float duration = CalculateDuration(damage);
        entity?.ReceiveKnockback(knockback, duration);
    }
    Vector2 CalculateKnockback(float damage, Transform damageDealer)
    {
        int direction = CalculateKnockbackDir(damageDealer);
        // Heavy knockback or not
        Vector2 knockback = IsHeavyDamage(damage) ? heavyKnockbackPower : knockbackPower;

        knockback.x *= direction;

        return knockback;
    }
    protected int CalculateKnockbackDir(Transform damageDealer)
    {
        //Calculate Direction
        return transform.position.x > damageDealer.position.x ? 1 : -1;
    }

    float CalculateDuration(float damage) => IsHeavyDamage(damage) ? heavyKnockbackDuration : knockbackDuration;
    bool IsHeavyDamage(float damage) => damage / entityStats.GetMaxHealth() > heavyDamageThreshold;
}
