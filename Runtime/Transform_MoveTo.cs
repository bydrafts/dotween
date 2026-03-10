using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Scripting;

namespace Drafts.DoTween.Tweens
{
    [Preserve, Serializable]
    public class Transform_MoveTo : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Transform endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping;

        public Tweener Play() => target.DOMove(endValue.position, duration, snapping);
    }
}