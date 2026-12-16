using System.Collections;
using UnityEngine;

public class Entity_StatusHandler : MonoBehaviour
{
    Entity entity;
    Entity_VFX entityVfx;
    Entity_Stats entityStats;
    Entity_Health entityHealth;
    ElementType currentEffect = ElementType.None;

    [Header("Electrify effect details")]
    [SerializeField] GameObject lightningStrikeVfx;
    [SerializeField] float currentCharge;
    [SerializeField] float maximumCharge = 1f;
    Coroutine electrifyCo;

    void Awake()
    {
        entity = GetComponent<Entity>();
        entityHealth = GetComponent<Entity_Health>();
        entityStats = GetComponent<Entity_Stats>();
        entityVfx = GetComponent<Entity_VFX>();
    }
    public void ApplyElectrifyEffect(float duration, float damage, float charge)
    {
        float lightningResistance = entityStats.GetElementalResistance(ElementType.Lighting);
        float finalCharge = charge * (1-lightningResistance);

        currentCharge += finalCharge;
        if(currentCharge >= maximumCharge)
        {
            InstantiateLightningStrike(damage);
            StopElectrifyEffect();
            return;
        }
        if(electrifyCo != null) StopCoroutine(electrifyCo);

        electrifyCo = StartCoroutine(ElectrifyEffectCo(duration));
    }
    public void ApplyChillEffect(float duration, float slowMultiplier)
    {
        float iceResistance = entityStats.GetElementalResistance(ElementType.Ice);
        float finalDuration = duration * (1 - iceResistance);

        StartCoroutine(ChillEffectCo(finalDuration, slowMultiplier));
    }
    public void ApplyBurnEffect(float duration, float fireDamage)
    {
        float fireResistance = entityStats.GetElementalResistance(ElementType.Fire);
        float finalDamage = fireDamage * (1-fireResistance);

        StartCoroutine(BurnEffectCo(duration, finalDamage));
    }
    // HELPER METHODS
    void StopElectrifyEffect()
    {
        currentEffect = ElementType.None;
        currentCharge = 0;
        entityVfx.StopAllVfx();
    }

    void InstantiateLightningStrike(float damage)
    {
        Instantiate(lightningStrikeVfx, transform.position, Quaternion.identity);
        entityHealth.ReduceHealth(damage);
    }
    // Coroutines 
    IEnumerator ElectrifyEffectCo(float duration)
    {
        currentEffect = ElementType.Lighting;
        entityVfx.PlayOnStatusVfx(duration, ElementType.Lighting);

        yield return new WaitForSeconds(duration);
        StopElectrifyEffect();
    }
    IEnumerator ChillEffectCo(float duration, float slowMultiplier)
    {
        entity.SlowDownEntity(duration, slowMultiplier);
        currentEffect = ElementType.Ice;
        entityVfx.PlayOnStatusVfx(duration, ElementType.Ice);

        yield return new WaitForSeconds(duration);

        currentEffect = ElementType.None;
    }
    IEnumerator BurnEffectCo(float duration, float totalDamage)
    {
        currentEffect = ElementType.Fire;
        entityVfx.PlayOnStatusVfx(duration, ElementType.Fire);

        int ticksPerSecond = 2;
        int tickCount = Mathf.RoundToInt(ticksPerSecond * duration);

        float damagePerTick = totalDamage / tickCount;
        float tickInterval = 1f / ticksPerSecond;

        for(int i=0; i<tickCount; i++)
        {
            entityHealth.ReduceHealth(damagePerTick);
            yield return new WaitForSeconds(tickInterval);
        }

        currentEffect = ElementType.None;
    }
    public bool CanBeApplied(ElementType element)
    {
        if(element == ElementType.Lighting && currentEffect == ElementType.Lighting)
            return true;
        return currentEffect == ElementType.None;
    }
}
