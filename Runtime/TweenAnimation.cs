using DG.Tweening;
using UnityEngine;

namespace Drafts.DoTween
{
    public interface ISequenceAction
    {
        void Execute(Sequence s);
    }

    public interface ITweenAction
    {
        public Tweener Play();
    }

    public class TweenAnimation : MonoBehaviour
    {
        [SerializeReference] private ISequenceAction[] actions;

        private Sequence _sequence;

        public void Play()
        {
            if (_sequence == null)
            {
                _sequence = DOTween.Sequence();
                foreach (var action in actions)
                    action.Execute(_sequence);

                _sequence.SetAutoKill(false);
                _sequence.Pause();
            }

            _sequence.Restart();
        }

        private void OnValidate() => _sequence = null;
    }
}