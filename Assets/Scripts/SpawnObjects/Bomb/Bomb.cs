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

    private void Update()
    {
        Renderer.material.color = _colorProcessor.GiveTransparentColor(Renderer);
    }

    public override void Initialize(Vector3 position)
    {
        base.Initialize(position);
        _lifeTime = Range(MinLifeTime, MaxLifeTime + 1);
        StartCoroutine(Ditonate());
        Renderer.material.color = _colorProcessor.GiveBaseColor(Renderer);
    }

    private IEnumerator Ditonate()
    {
        var wait = new WaitForSeconds(1);
        bool isWork = true;
        int tempTime = 0;

        while (isWork)
        {
            
            yield return wait;

            if (tempTime < _lifeTime)
            {
                tempTime += 1;
            }
            else
            {
                isWork = false;
                TimeExpired?.Invoke(this);
                _exploder.Explode();
            }
        }
    }
}