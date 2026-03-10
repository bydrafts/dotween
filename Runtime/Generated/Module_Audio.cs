#if !DOTWEEN_NOAUDIO

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Scripting;

namespace Drafts.DoTween.Tweens
{
    [Preserve, Serializable]
    public class AudioSource_Fade : ITweenAction
    {
        [SerializeField] private AudioSource target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOFade(endValue, duration);
    }

    [Preserve, Serializable]
    public class AudioSource_Pitch : ITweenAction
    {
        [SerializeField] private AudioSource target;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOPitch(endValue, duration);
    }

    [Preserve, Serializable]
    public class AudioMixer_SetFloat : ITweenAction
    {
        [SerializeField] private AudioMixer target;
        [SerializeField] private string floatName;
        [SerializeField] private float endValue;
        [SerializeField] private float duration;

        public Tweener Play() => target.DOSetFloat(floatName, endValue, duration);
    }
}
#endif