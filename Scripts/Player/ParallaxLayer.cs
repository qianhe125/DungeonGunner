using System;
using UnityEngine;

[Serializable]
public class ParallaxLayer
{
    [SerializeField] Transform backGround;
    [SerializeField] float parallaxMultiplier;
    private float imageOffset=4f;

    private float imageFullWidth;
    private float imageHalfHeight;
    public void Move(float distance)
    {
        backGround.position = backGround.position + Vector3.right * distance * parallaxMultiplier;
    }
    public void CalculateImageWidth()
    {
        imageFullWidth = backGround.GetComponent<SpriteRenderer>().bounds.size.x;
        imageHalfHeight = imageFullWidth / 2f;
    }
    public void LoopBackground(float cameraLeftEdge,float cameraRightEdge)
    {
        float imageLeftEdge = backGround.position.x -  imageHalfHeight+imageOffset;
        float imageRightEdge = backGround.position.x + imageHalfHeight-imageOffset;
        if(imageRightEdge<cameraLeftEdge)
        {
            backGround.position += Vector3.right * imageFullWidth;
        }
        else if(imageLeftEdge>cameraRightEdge)
        {
            backGround.position -= Vector3.right * imageFullWidth;
        }
    }
}
