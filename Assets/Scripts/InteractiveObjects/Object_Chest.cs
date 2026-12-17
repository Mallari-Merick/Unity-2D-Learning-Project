using UnityEngine;

public class Object_Chest : MonoBehaviour , IDamageable
{
    Rigidbody2D rb => GetComponentInChildren<Rigidbody2D>();
    Animator animator => GetComponentInChildren<Animator>();
    Entity_VFX entityVfx => GetComponent<Entity_VFX>();
    [Header("Open Details")]
    [SerializeField] Vector2 openVelocity;
    public bool TakeDamage(float damage, float elementalDamage, ElementType element,Transform damageDealer)
    {
        entityVfx.PlayOnDamageVfx();
        animator.SetBool("chestOpen", true);
        rb.linearVelocity = new Vector2(0,3);
        rb.angularVelocity = Random.Range(-200, 200);

        return true;
    }
}
