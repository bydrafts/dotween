#if DOTWEEN

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Scripting;

namespace Drafts.DoTween.Tweens
{
    [Preserve, Serializable]
    public class Camera_Aspect : ITweenAction
    {
        [SerializeField] private Camera target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOAspect(endValue, duration);
    }

    [Preserve, Serializable]
    public class Camera_Color : ITweenAction
    {
        [SerializeField] private Camera target;
        [SerializeField] private Color endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOColor(endValue, duration);
    }

    [Preserve, Serializable]
    public class Camera_FarClipPlane : ITweenAction
    {
        [SerializeField] private Camera target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOFarClipPlane(endValue, duration);
    }

    [Preserve, Serializable]
    public class Camera_FieldOfView : ITweenAction
    {
        [SerializeField] private Camera target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOFieldOfView(endValue, duration);
    }

    [Preserve, Serializable]
    public class Camera_NearClipPlane : ITweenAction
    {
        [SerializeField] private Camera target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DONearClipPlane(endValue, duration);
    }

    [Preserve, Serializable]
    public class Camera_OrthoSize : ITweenAction
    {
        [SerializeField] private Camera target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOOrthoSize(endValue, duration);
    }

    [Preserve, Serializable]
    public class Camera_PixelRect : ITweenAction
    {
        [SerializeField] private Camera target;
        [SerializeField] private Rect endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOPixelRect(endValue, duration);
    }

    [Preserve, Serializable]
    public class Camera_Rect : ITweenAction
    {
        [SerializeField] private Camera target;
        [SerializeField] private Rect endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DORect(endValue, duration);
    }

    [Preserve, Serializable]
    public class Camera_ShakePositionF : ITweenAction
    {
        [SerializeField] private Camera target;
        [SerializeField] private float duration;
        [SerializeField] private float strength = 3f;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float randomness = 90f;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;

        public Tweener Play() => target.DOShakePosition(duration, strength, vibrato, randomness, fadeOut, randomnessMode);
    }

    [Preserve, Serializable]
    public class Camera_ShakePosition : ITweenAction
    {
        [SerializeField] private Camera target;
        [SerializeField] private float duration;
        [SerializeField] private Vector3 strength;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float randomness = 90f;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;

        public Tweener Play() => target.DOShakePosition(duration, strength, vibrato, randomness, fadeOut, randomnessMode);
    }

    [Preserve, Serializable]
    public class Camera_ShakeRotationF : ITweenAction
    {
        [SerializeField] private Camera target;
        [SerializeField] private float duration;
        [SerializeField] private float strength = 90f;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float randomness = 90f;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;

        public Tweener Play() => target.DOShakeRotation(duration, strength, vibrato, randomness, fadeOut, randomnessMode);
    }

    [Preserve, Serializable]
    public class Camera_ShakeRotation : ITweenAction
    {
        [SerializeField] private Camera target;
        [SerializeField] private float duration;
        [SerializeField] private Vector3 strength;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float randomness = 90f;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;

        public Tweener Play() => target.DOShakeRotation(duration, strength, vibrato, randomness, fadeOut, randomnessMode);
    }

    [Preserve, Serializable]
    public class Light_Color : ITweenAction
    {
        [SerializeField] private Light target;
        [SerializeField] private Color endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOColor(endValue, duration);
    }

    [Preserve, Serializable]
    public class Light_Intensity : ITweenAction
    {
        [SerializeField] private Light target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOIntensity(endValue, duration);
    }

    [Preserve, Serializable]
    public class Light_ShadowStrength : ITweenAction
    {
        [SerializeField] private Light target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOShadowStrength(endValue, duration);
    }

    [Preserve, Serializable]
    public class TrailRenderer_Resize : ITweenAction
    {
        [SerializeField] private TrailRenderer target;
        [SerializeField] private float toStartWidth;
        [SerializeField] private float toEndWidth;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOResize(toStartWidth, toEndWidth, duration);
    }

    [Preserve, Serializable]
    public class TrailRenderer_Time : ITweenAction
    {
        [SerializeField] private TrailRenderer target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOTime(endValue, duration);
    }

    [Preserve, Serializable]
    public class Transform_Move : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOMove(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Transform_MoveX : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOMoveX(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Transform_MoveY : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOMoveY(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Transform_MoveZ : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOMoveZ(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Transform_LocalMove : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOLocalMove(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Transform_LocalMoveX : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOLocalMoveX(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Transform_LocalMoveY : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOLocalMoveY(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Transform_LocalMoveZ : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOLocalMoveZ(endValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Transform_Rotate : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 endValue;
        [SerializeField] private float duration;
        [SerializeField] private RotateMode mode = RotateMode.Fast;

        public Tweener Play() => target.DORotate(endValue, duration, mode);
    }

    [Preserve, Serializable]
    public class Transform_RotateQuaternion : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Quaternion endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DORotateQuaternion(endValue, duration);
    }

    [Preserve, Serializable]
    public class Transform_LocalRotate : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 endValue;
        [SerializeField] private float duration;
        [SerializeField] private RotateMode mode = RotateMode.Fast;

        public Tweener Play() => target.DOLocalRotate(endValue, duration, mode);
    }

    [Preserve, Serializable]
    public class Transform_LocalRotateQuaternion : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Quaternion endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOLocalRotateQuaternion(endValue, duration);
    }

    [Preserve, Serializable]
    public class Transform_Scale : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOScale(endValue, duration);
    }

    [Preserve, Serializable]
    public class Transform_ScaleF : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOScale(endValue, duration);
    }

    [Preserve, Serializable]
    public class Transform_ScaleX : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOScaleX(endValue, duration);
    }

    [Preserve, Serializable]
    public class Transform_ScaleY : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOScaleY(endValue, duration);
    }

    [Preserve, Serializable]
    public class Transform_ScaleZ : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOScaleZ(endValue, duration);
    }

    [Preserve, Serializable]
    public class Transform_PunchPosition : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 punch;
        [SerializeField] private float duration;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float elasticity = 1f;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOPunchPosition(punch, duration, vibrato, elasticity, snapping);
    }

    [Preserve, Serializable]
    public class Transform_PunchScale : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 punch;
        [SerializeField] private float duration;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float elasticity = 1f;

        public Tweener Play() => target.DOPunchScale(punch, duration, vibrato, elasticity);
    }

    [Preserve, Serializable]
    public class Transform_PunchRotation : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 punch;
        [SerializeField] private float duration;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float elasticity = 1f;

        public Tweener Play() => target.DOPunchRotation(punch, duration, vibrato, elasticity);
    }

    [Preserve, Serializable]
    public class Transform_ShakePositionF : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float duration;
        [SerializeField] private float strength = 1f;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float randomness = 90f;
        [SerializeField] private bool snapping = false;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;

        public Tweener Play() => target.DOShakePosition(duration, strength, vibrato, randomness, snapping, fadeOut, randomnessMode);
    }

    [Preserve, Serializable]
    public class Transform_ShakePosition : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float duration;
        [SerializeField] private Vector3 strength;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float randomness = 90f;
        [SerializeField] private bool snapping = false;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;

        public Tweener Play() => target.DOShakePosition(duration, strength, vibrato, randomness, snapping, fadeOut, randomnessMode);
    }

    [Preserve, Serializable]
    public class Transform_ShakeRotationF : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float duration;
        [SerializeField] private float strength = 90f;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float randomness = 90f;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;

        public Tweener Play() => target.DOShakeRotation(duration, strength, vibrato, randomness, fadeOut, randomnessMode);
    }

    [Preserve, Serializable]
    public class Transform_ShakeRotation : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float duration;
        [SerializeField] private Vector3 strength;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float randomness = 90f;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;

        public Tweener Play() => target.DOShakeRotation(duration, strength, vibrato, randomness, fadeOut, randomnessMode);
    }

    [Preserve, Serializable]
    public class Transform_ShakeScaleF : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float duration;
        [SerializeField] private float strength = 1f;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float randomness = 90f;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;

        public Tweener Play() => target.DOShakeScale(duration, strength, vibrato, randomness, fadeOut, randomnessMode);
    }

    [Preserve, Serializable]
    public class Transform_ShakeScale : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private float duration;
        [SerializeField] private Vector3 strength;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float randomness = 90f;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;

        public Tweener Play() => target.DOShakeScale(duration, strength, vibrato, randomness, fadeOut, randomnessMode);
    }

    [Preserve, Serializable]
    public class Light_BlendableColor : ITweenAction
    {
        [SerializeField] private Light target;
        [SerializeField] private Color endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOBlendableColor(endValue, duration);
    }

    [Preserve, Serializable]
    public class Transform_BlendableMoveBy : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 byValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOBlendableMoveBy(byValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Transform_BlendableLocalMoveBy : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 byValue;
        [SerializeField] private float duration;
        [SerializeField] private bool snapping = false;

        public Tweener Play() => target.DOBlendableLocalMoveBy(byValue, duration, snapping);
    }

    [Preserve, Serializable]
    public class Transform_BlendableRotateBy : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 byValue;
        [SerializeField] private float duration;
        [SerializeField] private RotateMode mode = RotateMode.Fast;

        public Tweener Play() => target.DOBlendableRotateBy(byValue, duration, mode);
    }

    [Preserve, Serializable]
    public class Transform_BlendableLocalRotateBy : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 byValue;
        [SerializeField] private float duration;
        [SerializeField] private RotateMode mode = RotateMode.Fast;

        public Tweener Play() => target.DOBlendableLocalRotateBy(byValue, duration, mode);
    }

    [Preserve, Serializable]
    public class Transform_BlendablePunchRotation : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 punch;
        [SerializeField] private float duration;
        [SerializeField] private int vibrato = 10;
        [SerializeField] private float elasticity = 1f;

        public Tweener Play() => target.DOBlendablePunchRotation(punch, duration, vibrato, elasticity);
    }

    [Preserve, Serializable]
    public class Transform_BlendableScaleBy : ITweenAction
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 byValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOBlendableScaleBy(byValue, duration);
    }
}
#endif