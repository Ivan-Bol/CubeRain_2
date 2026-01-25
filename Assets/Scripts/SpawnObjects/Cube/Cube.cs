using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.Random;

[RequireComponent(typeof(Renderer))]
public class Cube : Item
{
    [SerializeField] private ColorProcessor _colorProcessor;
    [SerializeField] private Color _defaultColor;

    private bool _isCollided;

    public event Action<Cube> TimeExpired;

    private void Awake()
    {
        Renderer.material.color = _colorProcessor.GiveBaseColor(Renderer);
    }

    public override void Initialize(Vector3 position)
    {
        base.Initialize(position);
        _isCollided = false;

        Repaint(_defaultColor);
    }

    private void Repaint(Color color)
    {
        Renderer.material.color = color;
    }

    private IEnumerator ReportAboutCollision()
    {
        var wait = new WaitForSeconds(Range(MinLifeTime, MaxLifeTime + 1));

        yield return wait;

        TimeExpired?.Invoke(this);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_isCollided == false && collision.gameObject.TryGetComponent<Platform>(out _))
        {
            _isCollided = true;

            Repaint(_colorProcessor.GenerateRandomColor());

            StartCoroutine(ReportAboutCollision());
        }
    }
}