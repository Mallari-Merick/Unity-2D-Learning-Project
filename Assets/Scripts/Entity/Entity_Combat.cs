using UnityEngine;

public class Entity_Combat : MonoBehaviour
{
    Entity_VFX entityVfx;
    Entity_Stats stats;
    [Header("Target detection")] 
    [SerializeField] Transform targetCheck;
    [SerializeField] float targetCheckRadius = 1;
    [SerializeField] LayerMask whatIsTarget;
    [Header("Status effect details")]
    [SerializeField] float defaultDuration = 3;
    [SerializeField] float chillSlowMultiplier =.2f;
    [SerializeField] float electrifyChargeBuildUp = .4f;

    void Awake()
    {
        entityVfx = GetComponent<Entity_VFX>();
        stats = GetComponent<Entity_Stats>();
    }
    public void PerformAttack()
    {
        GetDetectedColliders();
        foreach(var target in GetDetectedColliders())
        {
            IDamageable damageable = target.GetComponent<IDamageable>();
            if(damageable == null) continue;
            float elementalDamage = stats.GetElementalDamage(out ElementType element);
            float damage = stats.GetPhysicalDamage(out bool isCrit);

            bool targetGotHit = damageable.TakeDamage(damage, elementalDamage, element, transform);
            if(element != ElementType.None)
                ApplyStatusEffect(target.transform, element);

            if (targetGotHit)
            {
                entityVfx.UpdateOnHitColor(element);
                entityVfx.CreateOnHitVFX(target.transform, isCrit);
            }
        }
    }
    public void ApplyStatusEffect(Transform target, ElementType element, float scaleFactor = 1f)
    {
        Entity_StatusHandler statusHandler = target.GetComponent<Entity_StatusHandler>();
        if(statusHandler == null) return;
        if(element == ElementType.Ice && statusHandler.CanBeApplied(ElementType.Ice))
            statusHandler.ApplyChillEffect(defaultDuration, chillSlowMultiplier);
        if(element == ElementType.Fire && statusHandler.CanBeApplied(ElementType.Fire))
        {
            float fireDamage = stats.offense.fireDamage.GetValue() * scaleFactor;
            statusHandler.ApplyBurnEffect(defaultDuration, fireDamage);
        }
        if(element == ElementType.Lighting && statusHandler.CanBeApplied(ElementType.Lighting))
        {
            float lightningDamage = stats.offense.lightningDamage.GetValue() * scaleFactor;
            statusHandler.ApplyElectrifyEffect(defaultDuration, lightningDamage, electrifyChargeBuildUp);
        }
    }
    protected Collider2D[] GetDetectedColliders() => Physics2D.OverlapCircleAll(targetCheck.position, targetCheckRadius, whatIsTarget);
    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(targetCheck.position, targetCheckRadius);
    }
}
