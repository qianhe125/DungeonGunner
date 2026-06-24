using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField] Camera mainCamera;
    private float lastCameraPositionX;
    private float cameraWidth;

    [SerializeField] ParallaxLayer[] parallaxLayers;


    private void Start()
    {
        cameraWidth = mainCamera.orthographicSize * mainCamera.aspect;
        CalculateImageWidth();
    }
    
    private void FixedUpdate()
    {
        float currentPositionX=mainCamera.transform.position.x;
        float distanceToMove = currentPositionX - lastCameraPositionX;
        lastCameraPositionX=currentPositionX;

        float cameraLeftEdge = mainCamera.transform.position.x - cameraWidth / 2f;
        float cameraRightEdge = mainCamera.transform.position.x + cameraWidth / 2f;
        foreach(var parallaxLayer in parallaxLayers)
        {
            parallaxLayer.Move(distanceToMove);
            parallaxLayer.LoopBackground(cameraLeftEdge,cameraRightEdge);
        }
    }
    private void CalculateImageWidth()
    {
        foreach(var parallaxLayer in parallaxLayers)
        {
            parallaxLayer.CalculateImageWidth();
        }
    }
}
