using UnityEngine;

public class Entity_AnimationTriggers : MonoBehaviour
{
    Entity entity;
    Entity_Combat entityCombat;

    protected virtual void Awake()
    {
        entity = GetComponentInParent<Entity>();
        entityCombat = GetComponentInParent<Entity_Combat>();
    }

    void CurrentStateTrigger()
    {
        entity.CurrentStateAnimationTrigger();
    }
    void AttackTrigger()
    {
        entityCombat.PerformAttack();
    }
}
