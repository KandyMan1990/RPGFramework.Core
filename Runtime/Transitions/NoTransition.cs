namespace RPGFramework.Core.Transitions
{
    /// <summary>
    /// No transition at all: named as a change's cover, the change is made in plain sight, what was on the screen still there
    /// and no reveal after it, as a menu opens over a battle left beneath it. Input is held back until the change is made, as
    /// under any cover. Its seconds time only a music fade taken over the cover. For a change that leaves a camera drawing
    /// throughout, as the scenes going and coming are seen too. Core ships one, <c>NoTransition</c>.
    /// </summary>
    internal sealed class NoTransition : TransitionAsset
    {
        internal override bool HidesScreen => false;

        protected internal override TransitionPlayback Begin(TransitionContext context)
        {
            return new NothingDrawn();
        }

        private sealed class NothingDrawn : TransitionPlayback
        {
            protected internal override void Show(float covered)
            {
            }

            protected internal override void End()
            {
            }
        }
    }
}
