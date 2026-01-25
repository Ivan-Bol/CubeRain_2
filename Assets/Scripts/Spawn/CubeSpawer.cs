using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.Random;

public class CubeSpawer : Spawner<Cube>
{
    [SerializeField] private int _minCoordinate;
    [SerializeField] private int _maxCoordinate;
    [SerializeField] private float _time;

    public event Action<Vector3> CubeReleased;

    private void Start()
    {
        StartCoroutine(SpawnCubes());
    }

    protected override void ActionOnGet(Cube cube)
    {
        base.ActionOnGet(cube);
        cube.TimeExpired += ReleaseItem;
    }

    protected override void ActionOnRelease(Cube cube)
    {
        CubeReleased?.Invoke(cube.transform.position);
        cube.TimeExpired -= ReleaseItem;
        base.ActionOnRelease(cube);
    }

    private Vector3 GenerateCubePosition()
    {
        Vector3 position;
        position.y = _maxCoordinate;
        position.x = Range(_minCoordinate, _maxCoordinate);
        position.z = Range(_minCoordinate, _maxCoordinate);

        return position;
    }

    private IEnumerator SpawnCubes()
    {
        var wait = new WaitForSeconds(_time);
        bool isWork = true;

        while (isWork)
        {
            GetItem(GenerateCubePosition());

            yield return wait;
        }
    }
}