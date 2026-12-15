using IPA.Config.Stores;
using IPA.Config.Stores.Attributes;
using IPA.Config.Stores.Converters;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo(GeneratedStore.AssemblyVisibilityTarget)]
namespace ClearMind
{
    public enum WallFill
    {
        Visible,
        HiddenOnDecorative,
        HiddenOnAll
    }

    public enum DecorativeOutline
    {
        Visible,
        HiddenInHeadset,
        HiddenEverywhere
    }

    public class Config
    {
        public static Config Instance;

        // Set automatically per map (off for Noodle/Mapping Extensions/Vivify), so it isn't saved.
        [Ignore]
        public virtual bool Enabled { get; set; } = false;

        [UseConverter(typeof(EnumConverter<WallFill>))]
        public virtual WallFill WallFill { get; set; } = WallFill.Visible;

        [UseConverter(typeof(EnumConverter<DecorativeOutline>))]
        public virtual DecorativeOutline DecorativeOutline { get; set; } = DecorativeOutline.Visible;

        /// <summary>
		/// This is called whenever BSIPA reads the config from disk (including when file changes are detected).
		/// </summary>
		public virtual void OnReload()
        {
            // Do stuff after config is read from disk.
        }

        /// <summary>
        /// Call this to force BSIPA to update the config file. This is also called by BSIPA if it detects the file was modified.
        /// </summary>
        public virtual void Changed()
        {
            // Do stuff when the config is changed.
        }

        /// <summary>
        /// Call this to have BSIPA copy the values from <paramref name="other"/> into this config.
        /// </summary>
        public virtual void CopyFrom(Config other)
        {
            // This instance's members populated from other
        }
    }
}
