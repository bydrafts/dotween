#if !DOTWEEN_NOPHYSICS2D

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Scripting;

namespace Drafts.DoTween.Tweens
{
    [Preserve, Serializable]
    public class Rigidbody2D_Move : ITweenAction
    {
        [SerializeField] private Rigidbody2D target;
        [SerializeField] private Vector2 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOMove(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Rigidbody2D_MoveX : ITweenAction
    {
        [SerializeField] private Rigidbody2D target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOMoveX(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Rigidbody2D_MoveY : ITweenAction
    {
        [SerializeField] private Rigidbody2D target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOMoveY(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Rigidbody2D_Rotate : ITweenAction
    {
        [SerializeField] private Rigidbody2D target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DORotate(endValue, duration);
    }
}
#endif