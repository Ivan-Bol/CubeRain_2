using UnityEngine;

public class SpawnProcessor : MonoBehaviour
{
    [SerializeField] private CubeSpawer _cubeSpawner;
    [SerializeField] private BombSpawner _bombSpawner;

    private void OnEnable()
    {
        _cubeSpawner.CubeReleased += DetectCubeRelease;
    }

    private void OnDisable()
    {
        _cubeSpawner.CubeReleased -= DetectCubeRelease;
    }

    private void DetectCubeRelease(Vector3 position)
    {
        _bombSpawner.GetItem(position);
    }
}
