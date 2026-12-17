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
            var spec = new ThemeSpec
            {
                Background = Rgb(0x171421), Surface = Rgb(0x211d30),
                SurfaceHigh = Rgb(0x302943), SurfaceFocused = Rgb(0x302943),
                CardInfo = Rgb(0x211b2c), CardInfoFocused = Rgb(0xe9e1ff),
                CardTextFocused = Rgb(0x211b2c), Accent = Rgb(0xa78bfa),
                PageTint = Rgb(0x171421), Text = Rgb(0xf5f1ff),
                TextDim = Rgb(0xc0b8d2), TextMuted = Rgb(0x8f879f),
                Panel = Rgb(0x201b2b), PanelLine = Rgb(0x393149),
                Success = Rgb(0xa78bfa),
                GlassButton = new Color(0.19f, 0.16f, 0.27f, 0.78f),
                GlassPanel = new Color(0.13f, 0.11f, 0.18f, 0.72f),
                GlassHigh = new Color(1f, 1f, 1f, 0.15f),
                IconDim = new Color(0.65f, 0.61f, 0.72f, 1f),
                TitleSize = 38f, BodySize = 25f, SmallSize = 19f,
                CardRadius = 18, PanelRadius = 22,
            };
            var home = new HomeSpec();
            home.Rows.Card = "glass";
            home.Rows.Top = 105;
            home.Rows.CardWidth = 352;
            home.Rows.CardGap = 30;
            home.Rows.RowHeight = 390;
            home.Rows.GridColumns = 5;
            home.Rows.GridCardWidth = 330;
            home.Rows.GridGap = 30;
            home.Rows.GridRowHeight = 300;
            home.Rows.GridTitledRowHeight = 360;
            home.GridTop = 120;
            home.TintBelowFirstRow = true;
            spec.Home = home;
            spec.Rail = RailSpec.Overlay();
            return spec;
        }

        private static Color Rgb(int rgb) =>
            new Color(((rgb >> 16) & 0xff) / 255f, ((rgb >> 8) & 0xff) / 255f, (rgb & 0xff) / 255f, 1f);
    }
}
