using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    Camera mainCamera;
    float lastCameraPositionX;
    float cameraHalfWidth;
    [SerializeField] ParallaxLayer[] backgroundLayers;
    void Awake()
    {
        mainCamera = Camera.main;
        cameraHalfWidth = mainCamera.orthographicSize * mainCamera.aspect;
        CalculateImageLength();
    }
    void FixedUpdate()
    {
        float currentCameraPositionX = mainCamera.transform.position.x;
        float distanceToMove = currentCameraPositionX - lastCameraPositionX;
        lastCameraPositionX = currentCameraPositionX;

        float cameraLeftEdge = currentCameraPositionX - cameraHalfWidth;
        float cameraRightEdge = currentCameraPositionX + cameraHalfWidth;

        foreach(ParallaxLayer layer in backgroundLayers)
        {
            layer.Move(distanceToMove);
            layer.LoopBackground(cameraLeftEdge, cameraRightEdge);
        }
    }
    void CalculateImageLength()
    {
        foreach(ParallaxLayer layer in backgroundLayers)
            layer.CalculateImageWidth();
    }
}
