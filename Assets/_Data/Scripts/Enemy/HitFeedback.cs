using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class HitFeedback : LoadComponents
{
    [SerializeField] string pathDotweenAnimation;
    [SerializeField] DOTweenAnimation hitFeedbackAnimation;
    protected override void LoadComponent()
    {
        if (hitFeedbackAnimation == null)
            hitFeedbackAnimation = transform.Find(pathDotweenAnimation)?.GetComponent<DOTweenAnimation>();
    }

    protected override void LoadComponentRuntime()
    {

    }

    public void PlayHitFeedback()
    {
        if (hitFeedbackAnimation == null)
            return;

        hitFeedbackAnimation.DORestart();
    }
}
