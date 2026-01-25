using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Item : MonoBehaviour
{
    [SerializeField] protected MeshRenderer Renderer;
    [SerializeField] protected int MinLifeTime;
    [SerializeField] protected int MaxLifeTime;

    public virtual void Initialize(Vector3 position) 
    {
        transform.position = position; 
    }
}