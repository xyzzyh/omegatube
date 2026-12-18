using System.Collections.Generic;
using Tizen.NUI;

namespace OmegaTube.Ui
{
    public sealed class SurfaceSpec
    {
        public string Path;
        public SurfaceSpec(string path) { Path = path; }
    }

    public sealed class ThemeSpec
    {
        public Color Background = Rgb(0x000000);
        public Color Surface = Rgb(0x262626);
        public Color SurfaceHigh = Rgb(0x3a3a3a);
        public Color SurfaceFocused = Rgb(0x3a3a3a);
        public Color CardInfo = Rgb(0x1f1f1f);
        public Color CardInfoFocused = Rgb(0xe3e3e3);
        public Color CardTextFocused = Rgb(0x2a2a2a);
        public Color Accent = Rgb(0xe52d27);
        public Color PageTint = Rgb(0x0F121C);
        public Color Text = Rgb(0xf1f1f1);
        public Color TextDim = Rgb(0xaaaaaa);
        public Color Scrim = new Color(0f, 0f, 0f, 0.65f);
        public Color Panel = Rgb(0x181818);
        public Color PanelLine = Rgb(0x2c2c2c);
        public Color TextMuted = Rgb(0x6f6f6f);
        public Color Success = Rgb(0x2ba640);
        public Color GlassButton = new Color(0.24f, 0.24f, 0.24f, 0.6f);
        public Color GlassPanel = new Color(0.10f, 0.11f, 0.14f, 0.34f);
        public Color GlassHigh = new Color(1f, 1f, 1f, 0.16f);
        public Color IconTint = Rgb(0xffffff);
        public Color IconDim = new Color(0.67f, 0.67f, 0.67f, 1f);
        public Color IconFocused = new Color(0.16f, 0.16f, 0.16f, 1f);
        public Color TextFocusedDim = new Color(0.33f, 0.33f, 0.33f, 1f);
        public float TitleSize = 34f;
        public float BodySize = 24f;
        public float SmallSize = 19f;
        public int CardRadius = 14;
        public int PanelRadius = 20;
        public SurfaceSpec PanelSurface, PanelLitSurface, PillSurface, PillLitSurface;
        public Dictionary<string, CardSpec> Cards = new Dictionary<string, CardSpec>
        {
            ["classic"] = CardSpec.Classic(),
            ["glass"] = CardSpec.Glass(),
            ["featured"] = CardSpec.Featured(),
        };
        public RailSpec Rail = RailSpec.Drawer();
        public HomeSpec Home = HomeSpec.Omega;
        public bool GlassScreens => PanelSurface != null;
        public static ThemeSpec Omega() => new ThemeSpec();

        public static ThemeSpec WaveMusic()
        {
            // Keep the canvas almost black; violet is an accent, not the colour of every surface.
            var spec = new ThemeSpec
            {
                Background = Rgb(0x09090D), Surface = Rgb(0x15151C),
                SurfaceHigh = Rgb(0x23232D), SurfaceFocused = Rgb(0x2D2B38),
                CardInfo = Rgb(0x14141A), CardInfoFocused = Rgb(0xF2EFF8),
                CardTextFocused = Rgb(0x17151D), Accent = Rgb(0xB18CFF),
                PageTint = Rgb(0x0B0B10), Text = Rgb(0xF5F4F8),
                TextDim = Rgb(0xB9B7C2), TextMuted = Rgb(0x777580),
                Panel = Rgb(0x111116), PanelLine = Rgb(0x292832),
                Success = Rgb(0x36C982),
                GlassButton = new Color(0.15f, 0.14f, 0.18f, 0.82f),
                GlassPanel = new Color(0.055f, 0.055f, 0.075f, 0.82f),
                GlassHigh = new Color(1f, 1f, 1f, 0.13f),
                IconDim = new Color(0.68f, 0.67f, 0.72f, 1f),
                TitleSize = 38f, BodySize = 25f, SmallSize = 19f,
                CardRadius = 20, PanelRadius = 24,
            };
            // Music home is a browsing surface, not a video-player hero. The old empty hero reserved
            // almost 400px above the first shelf when no featured track was selected, making the page
            // look unfinished. Use a compact, information-rich shelf layout instead.
            var home = new HomeSpec
            {
                Header = true,
                Hero = null,
                TintBelowFirstRow = false,
                GridTop = 200,
            };
            home.Rows.UnderRail = true;
            home.Rows.Card = "classic";       // titles and artists stay visible without requiring focus
            home.Rows.Top = 200;
            home.Rows.FirstCard = null;       // consistent artwork sizing across every music shelf
            home.Rows.FirstCardWidth = 270;
            home.Rows.FirstCardGap = 30;
            home.Rows.FirstRowHeight = 420;
            home.Rows.RowHeight = 420;
            home.Rows.CardWidth = 270;
            home.Rows.CardGap = 30;
            home.Rows.GridColumns = 5;
            home.Rows.GridCardWidth = 270;
            home.Rows.GridGap = 30;
            // Music shelves are static artwork; keep optional preview support available in Settings,
            // but don't spend decoder time animating every album tile.
            spec.Home = home;
            spec.Rail = RailSpec.Horizontal();
            return spec;
        }

        private static Color Rgb(int rgb) =>
            new Color(((rgb >> 16) & 0xff) / 255f, ((rgb >> 8) & 0xff) / 255f, (rgb & 0xff) / 255f, 1f);
    }
}
