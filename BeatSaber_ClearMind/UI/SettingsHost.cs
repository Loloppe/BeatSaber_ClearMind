using BeatSaberMarkupLanguage.Attributes;
using System.Collections.Generic;
using System.Linq;

namespace ClearMind.UI
{
    internal class SettingsHost
    {
        [UIValue("wall-fill-options")]
        private readonly List<object> wallFillOptions = new List<object> { ClearMind.WallFill.Visible, ClearMind.WallFill.HiddenOnDecorative, ClearMind.WallFill.HiddenOnAll };

        [UIValue("decorative-outline-options")]
        private readonly List<object> decorativeOutlineOptions = new List<object> { ClearMind.DecorativeOutline.Visible, ClearMind.DecorativeOutline.HiddenInHeadset, ClearMind.DecorativeOutline.HiddenEverywhere };

        [UIValue("wall-fill")]
        private WallFill WallFill
        {
            get => Config.Instance.WallFill;
            set => Config.Instance.WallFill = value;
        }

        [UIValue("decorative-outline")]
        private DecorativeOutline DecorativeOutline
        {
            get => Config.Instance.DecorativeOutline;
            set => Config.Instance.DecorativeOutline = value;
        }

        [UIAction("format-wall-fill")]
        private string FormatWallFill(object value)
        {
            switch ((WallFill)value)
            {
                case ClearMind.WallFill.HiddenOnDecorative: return "Hidden on decorative walls";
                case ClearMind.WallFill.HiddenOnAll: return "Hidden on all walls";
                default: return "Visible";
            }
        }

        [UIAction("format-decorative-outline")]
        private string FormatDecorativeOutline(object value)
        {
            switch ((DecorativeOutline)value)
            {
                case ClearMind.DecorativeOutline.HiddenInHeadset: return "Hidden in headset";
                case ClearMind.DecorativeOutline.HiddenEverywhere: return "Hidden everywhere";
                default: return "Visible";
            }
        }
    }
}
