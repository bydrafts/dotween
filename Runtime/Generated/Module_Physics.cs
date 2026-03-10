#if !DOTWEEN_NOPHYSICS

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Scripting;

namespace Drafts.DoTween.Tweens
{
    [Preserve, Serializable]
    public class Rigidbody_Move : ITweenAction
    {
        [SerializeField] private Rigidbody target;
        [SerializeField] private Vector3 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOMove(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Rigidbody_MoveX : ITweenAction
    {
        [SerializeField] private Rigidbody target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOMoveX(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Rigidbody_MoveY : ITweenAction
    {
        [SerializeField] private Rigidbody target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOMoveY(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Rigidbody_MoveZ : ITweenAction
    {
        [SerializeField] private Rigidbody target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOMoveZ(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Rigidbody_Rotate : ITweenAction
    {
        [SerializeField] private Rigidbody target;
        [SerializeField] private Vector3 endValue;
        [SerializeField] private float duration;
        [SerializeField] private RotateMode mode = RotateMode.Fast;

        public Tweener Play() => target.DORotate(endValue, duration, mode);
    }
}
#endif