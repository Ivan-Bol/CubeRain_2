using System.Collections.Generic;
using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private float _explosionRadius;
    [SerializeField] private float _explosionForce;

    private List<Rigidbody> GetExplodableObjects()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, _explosionRadius);

        List<Rigidbody> objects = new();

        foreach (Collider collider in colliders)
        {
            if (collider.attachedRigidbody != null)
                objects.Add(collider.attachedRigidbody);
        }

        return objects;
    }

    public void Explode()
    {
        List<Rigidbody> explodableObjects = GetExplodableObjects();
        
        foreach (Rigidbody item in explodableObjects)
            item.AddExplosionForce(_explosionForce, transform.position, _explosionRadius);
    }
}