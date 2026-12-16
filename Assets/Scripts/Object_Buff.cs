using System.Collections;
using UnityEngine;

[System.Serializable]
public class Buff
{
    public StatType type;
    public float value;
}

public class Object_Buff : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    Entity_Stats statsToModify;

    [Header("Buff details")]
    [SerializeField] Buff[] buffs;
    [SerializeField] string buffName;
    [SerializeField] float buffDuration = 4f;
    [SerializeField] bool canBeUsed = true;

    [Header("Floaty Movement")]
    [SerializeField] float floatSpeed = 1f;
    [SerializeField] float floatRange = .1f;
    Vector3 startPosition;

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        startPosition = transform.position;
    }

    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatRange;
        transform.position = startPosition + new Vector3(0, yOffset);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!canBeUsed) return;

        statsToModify = collision.GetComponent<Entity_Stats>();
        StartCoroutine(BuffCo(buffDuration));

    }
    IEnumerator BuffCo(float duration)
    {
        canBeUsed = false;
        spriteRenderer.color = Color.clear; // We cannot destroy a Gameobject when a coroutine is active.

        ApplyBuff(true);
        yield return new WaitForSeconds(duration);

        ApplyBuff(false);
        Destroy(gameObject);
    }

    void ApplyBuff(bool apply)
    {
        foreach(var buff in buffs)
        {
            if(apply)
                statsToModify.GetStatByType(buff.type).AddModifier(buff.value, buffName);
            else
                statsToModify.GetStatByType(buff.type).RemoveModifier(buffName);
        }
    }
}
