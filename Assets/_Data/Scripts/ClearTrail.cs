using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearTrail : LoadComponents
{
    [SerializeField] TrailRenderer trailRenderer;

    private void OnEnable()
    {
        trailRenderer.Clear();
        trailRenderer.emitting = true;
    }

    private void OnDisable()
    {
        trailRenderer.emitting = false;
    }

    protected override void LoadComponent()
    {
        if (trailRenderer == null)
            trailRenderer = GetComponent<TrailRenderer>();
    }

    protected override void LoadComponentRuntime()
    {

    }
}
