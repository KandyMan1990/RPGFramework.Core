using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Display
{
    /// <summary>
    /// Keeps each module's UI inside the part of the screen sure to be seen, as a television may cut the edges off and a
    /// phone has a notch: its root is padded by the rest, and the UI drawn smaller where the size its layouts are made for
    /// would no longer fit. What is <c>position: absolute</c> still fills the screen, as UI Toolkit pads no such element.
    /// </summary>
    internal sealed class SafeArea
    {
        // How often it is read again: a phone turned over keeps its size, so nothing says its notch has changed sides.
        private const long MILLISECONDS = 500;

        private readonly IGameWindow                      m_Window;
        private readonly Dictionary<PanelSettings, float> m_Scales;

        internal SafeArea(IGameWindow window)
        {
            m_Window = window;
            m_Scales = new Dictionary<PanelSettings, float>();
        }

        /// <summary>Keeps a UI inside it for as long as the UI is shown.</summary>
        internal void Keep(PanelSettings settings, VisualElement root)
        {
            bool isPadded = false;

            // Not touched until some of the screen is unsafe, so that a UI's own padding stays as it is on a computer.
            void Fit()
            {
                Rect area = m_Window.SafeArea;

                if (isPadded || area != new Rect(0f, 0f, 1f, 1f))
                {
                    isPadded = true;
                    Pad(settings, root, area);
                }
            }

            Fit();

            root.RegisterCallback<GeometryChangedEvent>(_ => Fit());
            root.schedule.Execute(Fit).Every(MILLISECONDS);
        }

#if UNITY_EDITOR
        /// <summary>Puts back what play mode changed in the project's own Panel Settings.</summary>
        internal void Restore()
        {
            foreach (KeyValuePair<PanelSettings, float> scale in m_Scales)
            {
                scale.Key.scale = scale.Value;
            }

            m_Scales.Clear();
        }
#endif

        private void Pad(PanelSettings settings, VisualElement root, Rect area)
        {
            Rect screen = root.panel != null ? root.panel.visualTree.layout : Rect.zero;

            // Not a number until the panel is first laid out, which then says so.
            if (!(screen.width > 0f))
            {
                return;
            }

            Scale(settings, area, screen);

            root.style.paddingLeft   = area.xMin * screen.width;
            root.style.paddingRight  = (1f - area.xMax) * screen.width;
            root.style.paddingTop    = area.yMin * screen.height;
            root.style.paddingBottom = (1f - area.yMax) * screen.height;
        }

        // By the rule the panel fits the screen by, for the part of it that is safe. A game's panel that fits it by another
        // rule is only padded.
        private void Scale(PanelSettings settings, Rect area, Rect screen)
        {
            if (settings.scaleMode != PanelScaleMode.ScaleWithScreenSize || settings.screenMatchMode != PanelScreenMatchMode.Expand)
            {
                return;
            }

            if (!m_Scales.TryGetValue(settings, out float scale))
            {
                scale = settings.scale;
                m_Scales.Add(settings, scale);
            }

            float2 fits   = new float2(screen.width, screen.height) / new float2(settings.referenceResolution.x, settings.referenceResolution.y);
            float  whole  = math.cmin(fits);
            float  safe   = math.cmin(fits * new float2(area.width, area.height));
            float  scaled = scale * safe / whole;

            if (math.abs(settings.scale - scaled) > 0.0001f)
            {
                settings.scale = scaled;
            }
        }
    }
}
