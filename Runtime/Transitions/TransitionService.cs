using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core.Input;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Transitions
{
    /// <summary>
    /// Covers and uncovers the screen, drawing on an overlay above every module's UI that lasts across module changes.
    /// Core covers and reveals around every change between modules; a module asks for its own steps, such as a field
    /// jump or a menu change. A cover asked for while the screen is covered, or a reveal while it is clear, does
    /// nothing; one asked for during another takes over from wherever the screen is, each playing its sound as it starts.
    /// Routed input is held back from a cover starting until a reveal starts, so the player may act as the screen clears;
    /// a module that should not keeps its own input off until it is revealed. On unscaled time, so it runs while the game
    /// is frozen. A change may be made in plain sight, by naming Core's <c>NoTransition</c> as its cover.
    /// </summary>
    public interface ITransitionService
    {
        /// <summary>
        /// Covers the screen with the transition whose name hashes to <paramref name="transition" /> in the game's
        /// <see cref="ITransitionDatabase" />, or with the default cover for <c>0</c>, completing once what it hides may
        /// change: once covered, or at once for a cover over a captured frame, which hides the screen from its first
        /// frame and plays on, and for <c>NoTransition</c>, which hides nothing and leaves nothing to reveal.
        /// </summary>
        Task CoverAsync(ulong transition = 0);

        /// <summary>
        /// Uncovers the screen with the transition whose name hashes to <paramref name="transition" />, or with the
        /// default reveal for <c>0</c>, once a cover still playing has finished: a cover always plays its full time.
        /// Completes <c>true</c> once the screen is clear, or <c>false</c> when a cover asked for meanwhile took over.
        /// </summary>
        Task<bool> RevealAsync(ulong transition = 0);

        /// <summary>
        /// How long the cover <paramref name="transition" /> names takes, <c>0</c> for the default's, for a music fade
        /// timed to it.
        /// </summary>
        float CoverSeconds(ulong transition = 0);
    }

    // The screen starts covered, so nothing shows until the first module is revealed. Black lies beneath the transition
    // while the screen is covered and under a captured frame: a transition drawn by a backdrop filter draws nothing in a
    // frame no camera renders, as when one module's scene has gone and the next's has not yet loaded.
    internal sealed class TransitionService : ITransitionService
    {
        private readonly IInputLock      m_InputLock;
        private readonly VisualElement   m_Host;
        private readonly VisualElement   m_Backdrop;
        private readonly TransitionLayer m_Layer;
        private readonly ISfxPlayer      m_SfxPlayer;

        private Task          m_Covering;
        private RenderTexture m_Frame;
        private bool          m_Locked;

        public TransitionService(ITransitionConfig config, ITransitionDatabase database, IInputLock inputLock, ISfxPlayer sfxPlayer)
        {
            m_InputLock = inputLock;
            m_Host      = CreateOverlay(config.PanelSettings);
            m_Backdrop  = CreateBackdrop(m_Host);
            m_Layer     = new TransitionLayer(m_Host, config, database);
            m_SfxPlayer = sfxPlayer;
            m_Covering  = Task.CompletedTask;
            m_Frame     = null;
            m_Locked    = false;

            m_Layer.Cut(0, true);
            LockInput();
        }

        async Task<bool> ITransitionService.RevealAsync(ulong transition)
        {
            await m_Covering;

            // Clear, so with nothing to reveal, though input is held where the change was made in plain sight.
            if (m_Layer.Covered <= 0f)
            {
                UnlockInput();
                m_Host.pickingMode = PickingMode.Ignore;

                return true;
            }

            TransitionAsset reveal = m_Layer.FindReveal(transition);

            PlaySound(reveal);

            Task<bool> revealing = m_Layer.PlayAsync(reveal, 0f, null);

            ClearBackdrop();
            UnlockInput();

            bool finished = await revealing;

            if (finished)
            {
                m_Host.pickingMode = PickingMode.Ignore;
            }

            return finished;
        }

        float ITransitionService.CoverSeconds(ulong transition)
        {
            float seconds = m_Layer.FindCover(transition).Seconds;

            return seconds;
        }

        async Task ITransitionService.CoverAsync(ulong transition)
        {
            if (m_Layer.Covered >= 1f)
            {
                return;
            }

            LockInput();
            m_Host.pickingMode = PickingMode.Position;

            TransitionAsset cover = m_Layer.FindCover(transition);

            if (!cover.HidesScreen)
            {
                PlaySound(cover);

                return;
            }

            ClearBackdrop();

            if (!cover.CapturesFrame)
            {
                PlaySound(cover);

                bool covered = await m_Layer.PlayAsync(cover, 1f, null);

                if (covered)
                {
                    m_Backdrop.style.display = DisplayStyle.Flex;
                }

                return;
            }

            m_Frame                  = await CaptureAsync();
            m_Backdrop.style.display = DisplayStyle.Flex;

            PlaySound(cover);

            m_Covering = m_Layer.PlayAsync(cover, 1f, m_Frame);
        }

        private void PlaySound(TransitionAsset transition)
        {
            if (transition.Sound != 0)
            {
                m_SfxPlayer.PlayAsync(transition.Sound).FireAndForget();
            }
        }

        private void ClearBackdrop()
        {
            m_Backdrop.style.display = DisplayStyle.None;

            if (m_Frame == null)
            {
                return;
            }

            m_Frame.Release();
            Object.Destroy(m_Frame);

            m_Frame = null;
        }

        private void LockInput()
        {
            if (m_Locked)
            {
                return;
            }

            m_Locked = true;
            m_InputLock.Lock();
        }

        private void UnlockInput()
        {
            if (!m_Locked)
            {
                return;
            }

            m_Locked = false;
            m_InputLock.Unlock();
        }

        // Taken once the frame has drawn, UI included. Where a texture's rows start at the top the capture comes out
        // upside down, so it is turned the right way up before a transition sees it.
        private static async Task<RenderTexture> CaptureAsync()
        {
            await Awaitable.EndOfFrameAsync();

            RenderTexture captured = new RenderTexture(Screen.width, Screen.height, 0);

            ScreenCapture.CaptureScreenshotIntoRenderTexture(captured);

            if (!SystemInfo.graphicsUVStartsAtTop)
            {
                return captured;
            }

            RenderTexture upright = new RenderTexture(Screen.width, Screen.height, 0);

            Graphics.Blit(captured, upright, new Vector2(1f, -1f), new Vector2(0f, 1f));

            captured.Release();
            Object.Destroy(captured);

            return upright;
        }

        private static VisualElement CreateOverlay(PanelSettings panelSettings)
        {
            GameObject overlay = new GameObject("Transitions");
            Object.DontDestroyOnLoad(overlay);

            VisualElement host = new VisualElement { pickingMode = PickingMode.Position };

            Fill(host);

            PanelRenderer panel = overlay.AddComponent<PanelRenderer>();
            panel.panelSettings = panelSettings;
            panel.RegisterUIReloadCallback((_, root, _) => root.Add(host));

            return host;
        }

        private static VisualElement CreateBackdrop(VisualElement host)
        {
            VisualElement backdrop = new VisualElement { pickingMode = PickingMode.Ignore };

            Fill(backdrop);
            backdrop.style.backgroundColor = Color.black;

            host.Add(backdrop);

            return backdrop;
        }

        private static void Fill(VisualElement element)
        {
            element.style.position = Position.Absolute;
            element.style.left     = 0f;
            element.style.top      = 0f;
            element.style.right    = 0f;
            element.style.bottom   = 0f;
        }
    }
}
