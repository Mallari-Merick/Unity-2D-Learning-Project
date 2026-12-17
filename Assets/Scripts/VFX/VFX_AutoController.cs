using UnityEngine;

public class VFX_AutoController : MonoBehaviour
{
    [SerializeField] bool autoDestroy;
    [SerializeField] float destroyDelay = 1f;
    [Space]
    [SerializeField] bool randomOffset = true;
    [SerializeField] bool randomRotation = true;
    [Header("Random Rotation")]
    [SerializeField] float minRotation = 0;
    [SerializeField] float maxRotation = 360;
    [Header("Random Position")]
    [SerializeField] float xMinOffset = -.3f;
    [SerializeField] float xMaxOffset = .3f;
    [Space]
    [SerializeField] float yMinOffset = -.3f;
    [SerializeField] float yMaxOffset = .3f;
    void Start()
    {
        if(autoDestroy)
            Destroy(gameObject, destroyDelay);
        ApplyRandomOffset();
        ApplyRandomRotation();
    }
    void ApplyRandomOffset()
    {
        if(!randomOffset) return;
        float xOffset = Random.Range(xMinOffset, xMaxOffset);
        float yOffset = Random.Range(yMinOffset, yMaxOffset);

        transform.position = transform.position + new Vector3(xOffset, yOffset);
    }

    void ApplyRandomRotation()
    {
        if(!randomRotation) return;
        float zRotation = Random.Range(minRotation, maxRotation);
        transform.Rotate(0,0, zRotation);
    }
}
