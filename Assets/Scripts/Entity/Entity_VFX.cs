using System.Collections;
using UnityEngine;

public class Entity_VFX : MonoBehaviour
{
    SpriteRenderer sr;
    Entity entity;
    [Header("On Taking Damage VFX")]
    [SerializeField] Material onDamageMaterial;
    [SerializeField] float onDamageVfxDuration = .1f;
    Material originalMaterial;
    Coroutine onDamageVfxCoroutine;

    [Header("On Doing Damage VFX")]
    [SerializeField] Color hitVfxColor = Color.white;
    [SerializeField] GameObject hitVfx;
    [SerializeField] GameObject critHitVfx;
    
    [Header("Element Colors")]
    [SerializeField] Color chillVfx = Color.cyan;
    [SerializeField] Color burnVfx = Color.red;
    [SerializeField] Color electrifyVfx = Color.yellow;
    Color originalHitVfxColor;

    void Awake()
    {
        entity = GetComponent<Entity>();
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.material;
        originalHitVfxColor = hitVfxColor;
    }
    public void PlayOnStatusVfx(float duration, ElementType element)
    {
        if(element == ElementType.Ice)
            StartCoroutine(PlayStatusVfxCo(duration, chillVfx));
        if(element == ElementType.Fire)
            StartCoroutine(PlayStatusVfxCo(duration, burnVfx));
        if(element == ElementType.Lighting)
            StartCoroutine(PlayStatusVfxCo(duration, electrifyVfx));
    }
    public void StopAllVfx()
    {
        StopAllCoroutines();
        sr.color = Color.white;
        sr.material = originalMaterial;
    }
    IEnumerator PlayStatusVfxCo(float duration, Color effectColor)
    {
        float tickInterval = .25f;
        float timeHasPassed = 0;

        Color lightColor = effectColor * 1.2f;
        Color darkColor = effectColor * 0.8f;

        bool toggle = false;

        while (timeHasPassed < duration)
        {
            sr.color = toggle ? lightColor : darkColor;
            toggle = !toggle;

            yield return new WaitForSeconds(tickInterval);
            timeHasPassed += tickInterval;
        }
        sr.color = Color.white;
    }
    public void CreateOnHitVFX(Transform target, bool isCrit)
    {
        GameObject hitPrefab = isCrit ? critHitVfx : hitVfx;
        GameObject vfx = Instantiate(hitPrefab, target.position, Quaternion.identity);
        vfx.GetComponentInChildren<SpriteRenderer>().color = hitVfxColor;

        if(entity.facingDir == -1 && isCrit)
            vfx.transform.Rotate(0,180,0);
    }
    public void UpdateOnHitColor(ElementType element)
    {
        switch (element)
        {
            case ElementType.Ice:
                hitVfxColor = chillVfx;
                break;
            case ElementType.Fire:
                hitVfxColor = burnVfx;
                break;
            case ElementType.None:
                hitVfxColor = originalHitVfxColor;
                break;
        }
    }
    public void PlayOnDamageVfx()
    {
        if(onDamageVfxCoroutine != null)
            StopCoroutine(onDamageVfxCoroutine);
        onDamageVfxCoroutine = StartCoroutine(OnDamageVfxCo());
    }
    IEnumerator OnDamageVfxCo()
    {
        sr.material = onDamageMaterial;

        yield return new WaitForSeconds(onDamageVfxDuration);
        sr.material = originalMaterial;
    }
}
