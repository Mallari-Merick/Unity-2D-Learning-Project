using UnityEngine;

public class UI_MiniHealthBar : MonoBehaviour
{
    Entity entity;
    void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    void OnEnable()
    {
        entity.OnFlipped += HandleFlip;
    }
    void OnDisable()
    {
        entity.OnFlipped -= HandleFlip;
    }
    void HandleFlip() => transform.rotation = Quaternion.identity;
}
