using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.Random;

public class Bomb : Item
{
    [SerializeField] private Exploder _exploder;
    [SerializeField] private ColorProcessor _colorProcessor;

    private int _lifeTime;

    public event Action<Bomb> TimeExpired;

    public override void Initialize(Vector3 position)
    {
        base.Initialize(position);
        _lifeTime = Range(MinLifeTime, MaxLifeTime + 1);
        Renderer.material.color = _colorProcessor.GiveBaseColor(Renderer);
        StartCoroutine(Ditonate());
    }

    private IEnumerator Ditonate()
    {
        float tempTime = 0;

        while (tempTime < _lifeTime)
        {
            tempTime += Time.deltaTime;
            Renderer.material.color = _colorProcessor.GiveTransparentColor(Renderer);

            yield return null;
        }

        TimeExpired?.Invoke(this);
        _exploder.Explode();
    }
}
