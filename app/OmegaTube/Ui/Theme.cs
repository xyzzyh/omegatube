using Tizen.NUI;

namespace OmegaTube.Ui
{
    public static class Theme
    {
        public static ThemeSpec Current { get; private set; } = ThemeSpec.Omega();
        public static string Active { get; private set; } = "omega";
        public static int Generation { get; private set; }

        public static void Apply(string uiStyle)
        {
            ThemeSpec spec;
            if (uiStyle == "wavemusic") spec = ThemeSpec.WaveMusic();
            else spec = uiStyle != "omega" ? Plugins.PluginStore.Load(uiStyle) : null;
            Current = spec ?? ThemeSpec.Omega();
            Active = spec != null ? uiStyle : "omega";
            Player = uiStyle == "wavemusic" ? ThemeSpec.WaveMusic() : ThemeSpec.Omega();
            if (uiStyle != "wavemusic") Player.Accent = Current.Accent;
            Generation++;
        }

        public static Color Background => Current.Background;
        public static Color Surface => Current.Surface;
        public static Color SurfaceHigh => Current.SurfaceHigh;
        public static Color SurfaceFocused => Current.SurfaceFocused;
        public static Color CardInfo => Current.CardInfo;
        public static Color CardInfoFocused => Current.CardInfoFocused;
        public static Color CardTextFocused => Current.CardTextFocused;
        public static Color Accent => Current.Accent;
        public static Color PageTint => Current.PageTint;
        public static Color Text => Current.Text;
        public static Color TextDim => Current.TextDim;
        public static Color Scrim => Current.Scrim;
        public static Color Panel => Current.Panel;
        public static Color PanelLine => Current.PanelLine;
        public static Color TextMuted => Current.TextMuted;
        public static Color Success => Current.Success;
        public static Color GlassButton => Current.GlassButton;
        public static Color GlassPanel => Current.GlassPanel;
        public static Color GlassHigh => Current.GlassHigh;
        public static Color IconTint => Current.IconTint;
        public static Color IconDim => Current.IconDim;
        public static Color IconFocused => Current.IconFocused;
        public static Color TextFocusedDim => Current.TextFocusedDim;
        public static ThemeSpec Player { get; private set; } = ThemeSpec.Omega();
        public static float TitleSize => Current.TitleSize;
        public static float BodySize => Current.BodySize;
        public static float SmallSize => Current.SmallSize;
        public static int CardRadius => Current.CardRadius;
        public static RailSpec Rail => Current.Rail;
        public static HomeSpec Home => Current.Home;
        public static int PanelRadius => Current.PanelRadius;
        public const int CardWidth = 352;
        public const int CardGap = 30;
        public const int FocusMargin = 30;
        public const int RowHeight = 470;
        public static int ThumbHeight(int cardWidth) => cardWidth * 9 / 16;

        private static string resources;
        private static readonly System.Collections.Generic.Dictionary<string, string> images = new System.Collections.Generic.Dictionary<string, string>();
        private static readonly System.Collections.Generic.Dictionary<string, string> icons = new System.Collections.Generic.Dictionary<string, string>();

        private static string Resolve(System.Collections.Generic.Dictionary<string, string> cache, string folder, string name)
        {
            if (!cache.TryGetValue(name, out string path))
            {
                resources = resources ?? Tizen.Applications.Application.Current.DirectoryInfo.Resource;
                path = System.IO.Path.Combine(resources, folder, name + ".png");
                cache[name] = path;
            }
            return path;
        }
        public static string Image(string name) => Resolve(images, "images", name);
        public static string ImagePath(string image) => System.IO.Path.IsPathRooted(image) ? image : Image(image);
        public static CardSpec Card(string name) =>
            name != null && Current.Cards.TryGetValue(name, out CardSpec spec) ? spec : Current.Cards["classic"];
        public static string Icon(string name) => Resolve(icons, "icons", name);
    }
}
