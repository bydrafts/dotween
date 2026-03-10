#if !DOTWEEN_NOSPRITES

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Scripting;

namespace Drafts.DoTween.Tweens
{
    [Preserve, Serializable]
    public class SpriteRenderer_Color : ITweenAction
    {
        [SerializeField] private SpriteRenderer target;
        [SerializeField] private Color endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOColor(endValue, duration);
    }

    [Preserve, Serializable]
    public class SpriteRenderer_Fade : ITweenAction
    {
        [SerializeField] private SpriteRenderer target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOFade(endValue, duration);
    }

    [Preserve, Serializable]
    public class SpriteRenderer_BlendableColor : ITweenAction
    {
        [SerializeField] private SpriteRenderer target;
        [SerializeField] private Color endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOBlendableColor(endValue, duration);
    }
}
#endif