using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Scripting;

namespace Drafts.DoTween.Tweens
{
    [Preserve, Serializable]
    public class Append : ISequenceAction
    {
        [SerializeReference] private ITweenAction action;
        [SerializeField] private Ease ease = Ease.OutQuad;
        public void Execute(Sequence s) => s.Append(action.Play().SetEase(ease));
    }

    [Preserve, Serializable]
    public class Join : ISequenceAction
    {
        [SerializeReference] private ITweenAction action;
        [SerializeReference] private Ease ease = Ease.OutQuad;
        public void Execute(Sequence s) => s.Join(action.Play().SetEase(ease));
    }
    
    [Preserve, Serializable]
    public class Insert : ISequenceAction
    {
        [SerializeField] private float time;
        [SerializeReference] private ITweenAction action;
        [SerializeReference] private Ease ease = Ease.OutQuad;
        public void Execute(Sequence s) => s.Insert(time, action.Play().SetEase(ease));
    }

    [Preserve, Serializable]
    public class Delay : ISequenceAction
    {
        [SerializeField] private float time;
        public void Execute(Sequence s) => s.AppendInterval(time);
    }

    [Preserve, Serializable]
    public class Callback : ISequenceAction
    {
        [SerializeField] private UnityEvent callback;
        public void Execute(Sequence s) => s.AppendCallback(callback.Invoke);
    }
}