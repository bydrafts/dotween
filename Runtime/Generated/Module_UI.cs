#if !DOTWEEN_NOUI

using System;
using System.Globalization;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Scripting;

namespace Drafts.DoTween.Tweens
{
    [Preserve, Serializable]
    public class CanvasGroup_Fade : ITweenAction
    {
        [SerializeField] private CanvasGroup target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOFade(endValue, duration);
    }

    [Preserve, Serializable]
    public class Graphic_Color : ITweenAction
    {
        [SerializeField] private Graphic target;
        [SerializeField] private Color endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOColor(endValue, duration);
    }

    [Preserve, Serializable]
    public class Graphic_Fade : ITweenAction
    {
        [SerializeField] private Graphic target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOFade(endValue, duration);
    }

    [Preserve, Serializable]
    public class Image_Color : ITweenAction
    {
        [SerializeField] private Image target;
        [SerializeField] private Color endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOColor(endValue, duration);
    }

    [Preserve, Serializable]
    public class Image_Fade : ITweenAction
    {
        [SerializeField] private Image target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOFade(endValue, duration);
    }

    [Preserve, Serializable]
    public class Image_FillAmount : ITweenAction
    {
        [SerializeField] private Image target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOFillAmount(endValue, duration);
    }

    [Preserve, Serializable]
    public class LayoutElement_FlexibleSize : ITweenAction
    {
        [SerializeField] private LayoutElement target;
        [SerializeField] private Vector2 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOFlexibleSize(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class LayoutElement_MinSize : ITweenAction
    {
        [SerializeField] private LayoutElement target;
        [SerializeField] private Vector2 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOMinSize(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class LayoutElement_PreferredSize : ITweenAction
    {
        [SerializeField] private LayoutElement target;
        [SerializeField] private Vector2 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOPreferredSize(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Outline_Color : ITweenAction
    {
        [SerializeField] private Outline target;
        [SerializeField] private Color endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOColor(endValue, duration);
    }

    [Preserve, Serializable]
    public class Outline_Fade : ITweenAction
    {
        [SerializeField] private Outline target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOFade(endValue, duration);
    }

    [Preserve, Serializable]
    public class Outline_Scale : ITweenAction
    {
        [SerializeField] private Outline target;
        [SerializeField] private Vector2 endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOScale(endValue, duration);
    }

    [Preserve, Serializable]
    public class RectTransform_AnchorPos : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private Vector2 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOAnchorPos(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class RectTransform_AnchorPosX : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOAnchorPosX(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class RectTransform_AnchorPosY : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOAnchorPosY(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class RectTransform_AnchorPos3D : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private Vector3 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOAnchorPos3D(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class RectTransform_AnchorPos3DX : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOAnchorPos3DX(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class RectTransform_AnchorPos3DY : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOAnchorPos3DY(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class RectTransform_AnchorPos3DZ : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOAnchorPos3DZ(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class RectTransform_AnchorMax : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private Vector2 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOAnchorMax(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class RectTransform_AnchorMin : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private Vector2 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOAnchorMin(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class RectTransform_Pivot : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private Vector2 endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOPivot(endValue, duration);
    }

    [Preserve, Serializable]
    public class RectTransform_PivotX : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOPivotX(endValue, duration);
    }

    [Preserve, Serializable]
    public class RectTransform_PivotY : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOPivotY(endValue, duration);
    }

    [Preserve, Serializable]
    public class RectTransform_SizeDelta : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private Vector2 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOSizeDelta(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class RectTransform_PunchAnchorPos : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private Vector2 punch;
        [SerializeField] private float duration;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float elasticity = 1f;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOPunchAnchorPos(punch, duration, vibrato, elasticity, snapping);
    }

    [Preserve, Serializable]
    public class RectTransform_ShakeAnchorPosF : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private float duration;
        [SerializeField] private float strength = 100f;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float randomness = 90f;
        [SerializeField] private bool snapping = false;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;

        public Tweener Play() => target.DOShakeAnchorPos(duration, strength, vibrato, randomness, snapping, fadeOut, randomnessMode);
    }

    [Preserve, Serializable]
    public class RectTransform_ShakeAnchorPos : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private float duration;
        [SerializeField] private Vector2 strength;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float randomness = 90f;
        [SerializeField] private bool snapping = false;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;

        public Tweener Play() => target.DOShakeAnchorPos(duration, strength, vibrato, randomness, snapping, fadeOut, randomnessMode);
    }

    [Preserve, Serializable]
    public class ScrollRect_NormalizedPos : ITweenAction
    {
        [SerializeField] private ScrollRect target;
        [SerializeField] private Vector2 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DONormalizedPos(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class ScrollRect_HorizontalNormalizedPos : ITweenAction
    {
        [SerializeField] private ScrollRect target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOHorizontalNormalizedPos(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class ScrollRect_VerticalNormalizedPos : ITweenAction
    {
        [SerializeField] private ScrollRect target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOVerticalNormalizedPos(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Slider_Value : ITweenAction
    {
        [SerializeField] private Slider target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOValue(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Text_Color : ITweenAction
    {
        [SerializeField] private Text target;
        [SerializeField] private Color endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOColor(endValue, duration);
    }

    [Preserve, Serializable]
    public class Text_Counter : ITweenAction
    {
        [SerializeField] private Text target;
        [SerializeField] private int fromValue;
        [SerializeField] private int endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool addThousandsSeparator = true;

        public Tweener Play() => target.DOCounter(fromValue, endValue, duration, addThousandsSeparator, CultureInfo.CurrentCulture);
    }

    [Preserve, Serializable]
    public class Text_Fade : ITweenAction
    {
        [SerializeField] private Text target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOFade(endValue, duration);
    }

    [Preserve, Serializable]
    public class Text_Text : ITweenAction
    {
        [SerializeField] private Text target;
        [SerializeField] private string endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool richTextEnabled = true;
        [SerializeField] private ScrambleMode scrambleMode = ScrambleMode.None;
        [SerializeField] private string scrambleChars = null;

        public Tweener Play() => target.DOText(endValue, duration, richTextEnabled, scrambleMode, scrambleChars);
    }

    [Preserve, Serializable]
    public class Graphic_BlendableColor : ITweenAction
    {
        [SerializeField] private Graphic target;
        [SerializeField] private Color endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOBlendableColor(endValue, duration);
    }

    [Preserve, Serializable]
    public class Image_BlendableColor : ITweenAction
    {
        [SerializeField] private Image target;
        [SerializeField] private Color endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOBlendableColor(endValue, duration);
    }

    [Preserve, Serializable]
    public class Text_BlendableColor : ITweenAction
    {
        [SerializeField] private Text target;
        [SerializeField] private Color endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOBlendableColor(endValue, duration);
    }

    [Preserve, Serializable]
    public class RectTransform_ShapeCircle : ITweenAction
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private Vector2 center;
        [SerializeField] private float endValueDegrees;
        [SerializeField] private float duration;
        [SerializeField] private bool relativeCenter = false;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOShapeCircle(center, endValueDegrees, duration, relativeCenter, snapping);
    }
}
#endif