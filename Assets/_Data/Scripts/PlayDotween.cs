using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PlayDotween : MonoBehaviour
{
    Tween tween;

    void Awake()
    {
        tween = transform
            .DOScale(1.2f, 0.5f)
            .From(1f)
            .SetEase(Ease.OutBack)
            .SetAutoKill(false)
            .Pause();
    }

    void OnEnable()
    {
        tween.Restart();
    }
}
