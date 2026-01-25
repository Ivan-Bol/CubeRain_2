using UnityEngine;
using UnityEngine.UIElements;

public class ColorProcessor : MonoBehaviour
{
    public Color GenerateRandomColor()
    {
        return Random.ColorHSV();
    }

    public Color GiveTransparentColor(MeshRenderer renderer)
    {
        float tempAlpha = Mathf.Lerp(renderer.material.color.a, 0, Time.deltaTime);
        return new Color(renderer.material.color.r, renderer.material.color.g, renderer.material.color.b, tempAlpha);
    }

    public Color GiveBaseColor(MeshRenderer renderer)
    {
        return new Color(renderer.material.color.r, renderer.material.color.g, renderer.material.color.b, 1);
    }
}