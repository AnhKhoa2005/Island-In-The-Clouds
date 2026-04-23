using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class CameraShake : SingleTon<CameraShake>
{
    [SerializeField] DOTweenAnimation shakeAnimation;

    public void Shake()
    {
        shakeAnimation.DORestart();
    }

    protected override void LoadComponent()
    {
        if (shakeAnimation == null)
            shakeAnimation = GetComponent<DOTweenAnimation>();
    }
}
