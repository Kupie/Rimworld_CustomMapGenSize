using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace CustomMapGenSize
{
    internal class Settings : ModSettings
    {
        /// <summary>
        /// The three settings our mod has.
        /// </summary>
        public bool forceMinSizeEnabledBool;
        public bool forceSetSizeEnabledBool;
        public int forcedSizeXInt = 100;
        public int forcedSizeYInt = 100;

        /// <summary>
        /// The part that writes our settings to file. Note that saving is by ref.
        /// </summary>
        public override void ExposeData()
        {
            Scribe_Values.Look(ref forceMinSizeEnabledBool, "forceMinSizeEnabledBool");
            Scribe_Values.Look(ref forceSetSizeEnabledBool, "forceSetSizeEnabledBool");
            Scribe_Values.Look(ref forcedSizeXInt, "forcedSizeXInt", 100);
            Scribe_Values.Look(ref forcedSizeYInt, "forcedSizeYInt", 100);
            base.ExposeData();
        }
    }

    public class CustomMapGenSize : Mod
    {
        /// <summary>
        /// CustomMapGenSize Settings
        /// </summary>
        Settings settings;

        /// <summary>
        /// A mandatory constructor which resolves the reference to our settings.
        /// </summary>
        /// <param name="content"></param>
        public CustomMapGenSize(ModContentPack content) : base(content)
        {
            this.settings = GetSettings<Settings>();
        }

        /// <summary>
        /// The (optional) GUI part to set your settings.
        /// </summary>
        /// <param name="inRect">A Unity Rect with the size of the settings window.</param>
        public override void DoSettingsWindowContents(Rect inRect)
        {
            string setMapText = "Minimum Map Size";

            Listing_Standard listingStandard = new Listing_Standard();
            listingStandard.Begin(inRect);
            if (!settings.forceSetSizeEnabledBool) {
                listingStandard.CheckboxLabeled("Enable Forced Minimum Sizes", ref settings.forceMinSizeEnabledBool, "If enabled, maps generated will be *at least* the below settings");
            } else {
                setMapText = "Forced Map Size";
                listingStandard.Label("Enable Forced Minimum Sizes");

            }

            if (!settings.forceMinSizeEnabledBool)
            {
                listingStandard.CheckboxLabeled("Enable Forced SET Sizes", ref settings.forceSetSizeEnabledBool, "If enabled, maps generated will be FORCED TO below settings, even if smaller!");
            } else {
                listingStandard.Label("Enable Forced SET Sizes");
            }

            // failsafe incase both get enabled somehow
            if (settings.forceMinSizeEnabledBool && settings.forceSetSizeEnabledBool)
            {
                settings.forceSetSizeEnabledBool = false;
                settings.forceMinSizeEnabledBool = false;
            }
            if (settings.forceMinSizeEnabledBool || settings.forceSetSizeEnabledBool)
            {
                listingStandard.Label(setMapText + " X (Horizontal): " + settings.forcedSizeXInt);
                settings.forcedSizeXInt = Mathf.RoundToInt(listingStandard.Slider(settings.forcedSizeXInt, 20f, 500f));
                listingStandard.Label(setMapText + " Y (Vertical): " + settings.forcedSizeYInt);
                settings.forcedSizeYInt = Mathf.RoundToInt(listingStandard.Slider(settings.forcedSizeYInt, 20f, 500f));
                listingStandard.Label("Note: Buildable size is 20 smaller than Map Size");
            }
            if ((   settings.forcedSizeXInt < 100f || 
                    settings.forcedSizeYInt < 100f ) &&
                settings.forceSetSizeEnabledBool
                )
            {
                listingStandard.Label("WARNING: SIZES LESS THAN 100 MAY BREAK THINGS! YOU HAVE BEEN WARNED");
            } else if (settings.forcedSizeXInt < 100f ||
                    settings.forcedSizeYInt < 100f)
            {
                listingStandard.Label("Minimum size set below 100 will have no effect, as Rimworld keeps it above 100 by default");
            }
                listingStandard.End();
            base.DoSettingsWindowContents(inRect);
        }

        /// <summary>
        /// Override SettingsCategory to show up in the list of settings.
        /// Using .Translate() is optional, but does allow for localisation.
        /// </summary>
        /// <returns>The (translated) mod name.</returns>
        public override string SettingsCategory()
        {
            return "Custom Map Gen Size";
        }
    }
}
