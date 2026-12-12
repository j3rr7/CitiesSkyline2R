using System.Collections.Generic;
using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;

namespace CitiesSkyline2R
{
    [FileLocation(nameof(CitiesSkyline2R))]
    [SettingsUITabOrder(PowerTab, WaterTab, GarbageTab)]
    [SettingsUIGroupOrder(PowerGroup, WaterGroup, GarbageGroup, OpGroup, ActionsGroup)]
    public class Setting : ModSetting
    {
        public const string PowerTab = "Power";
        public const string WaterTab = "Water";
        public const string GarbageTab = "Garbage";

        public const string PowerGroup = "PowerGenerators";
        public const string WaterGroup = "WaterFacilities";
        public const string GarbageGroup = "GarbageFacilities";
        public const string ActionsGroup = "Actions";
        public const string OpGroup = "Overpowered";

        public const int MaxMultiplier = 1000;

        public Setting(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        // --- Power Sliders ---

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUISlider(min = 1, max = MaxMultiplier, step = 1)]
        public int BasePowerMultiplier { get; set; }

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUISlider(min = 1, max = MaxMultiplier, step = 1)]
        public int WindPowerMultiplier { get; set; }

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUISlider(min = 1, max = MaxMultiplier, step = 1)]
        public int SolarPowerMultiplier { get; set; }

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUISlider(min = 1, max = MaxMultiplier, step = 1)]
        public int HydroPowerMultiplier { get; set; }

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUISlider(min = 1, max = MaxMultiplier, step = 1)]
        public int GeothermalPowerMultiplier { get; set; }

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUISlider(min = 1, max = MaxMultiplier, step = 1)]
        public int GarbagePowerMultiplier { get; set; }

        // --- Water & Sewage Sliders ---

        [SettingsUISection(WaterTab, WaterGroup)]
        [SettingsUISlider(min = 1, max = MaxMultiplier, step = 1)]
        public int WaterPumpingMultiplier { get; set; }

        [SettingsUISection(WaterTab, WaterGroup)]
        [SettingsUISlider(min = 1, max = MaxMultiplier, step = 1)]
        public int SewageOutletMultiplier { get; set; }

        // --- Garbage Sliders ---

        [SettingsUISection(GarbageTab, GarbageGroup)]
        [SettingsUISlider(min = 1, max = MaxMultiplier, step = 1)]
        public int GarbageProcessingMultiplier { get; set; }

        [SettingsUISection(GarbageTab, GarbageGroup)]
        [SettingsUISlider(min = 1, max = MaxMultiplier, step = 1)]
        public int GarbageStorageMultiplier { get; set; }

        // --- Overpowered Mode ---

        [SettingsUISection(PowerTab, OpGroup)]
        public bool MaxEverything { get; set; }

        // --- Reset Buttons ---

        [SettingsUISection(PowerTab, ActionsGroup)]
        [SettingsUIButton]
        public bool ResetToDefaults
        {
            set
            {
                SetDefaults();
                ApplyAndSave();
            }
        }

        [SettingsUISection(PowerTab, ActionsGroup)]
        [SettingsUIButton]
        public bool ResetToVanilla
        {
            set
            {
                BasePowerMultiplier = 1;
                WindPowerMultiplier = 1;
                SolarPowerMultiplier = 1;
                HydroPowerMultiplier = 1;
                GeothermalPowerMultiplier = 1;
                GarbagePowerMultiplier = 1;
                WaterPumpingMultiplier = 1;
                SewageOutletMultiplier = 1;
                GarbageProcessingMultiplier = 1;
                GarbageStorageMultiplier = 1;
                MaxEverything = false;
                ApplyAndSave();
            }
        }

        public override void SetDefaults()
        {
            BasePowerMultiplier = 10;
            WindPowerMultiplier = 10;
            SolarPowerMultiplier = 10;
            HydroPowerMultiplier = 10;
            GeothermalPowerMultiplier = 10;
            GarbagePowerMultiplier = 10;
            WaterPumpingMultiplier = 10;
            SewageOutletMultiplier = 10;
            GarbageProcessingMultiplier = 10;
            GarbageStorageMultiplier = 10;
            MaxEverything = false;
        }
    }

    public class LocaleEN : IDictionarySource
    {
        private readonly Setting _setting;

        public LocaleEN(Setting setting)
        {
            _setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { _setting.GetSettingsLocaleID(), "Utility Output Multiplier" },

                // Tabs & Groups
                { _setting.GetOptionTabLocaleID(Setting.PowerTab), "Power" },
                { _setting.GetOptionTabLocaleID(Setting.WaterTab), "Water & Sewage" },
                { _setting.GetOptionTabLocaleID(Setting.GarbageTab), "Garbage" },
                { _setting.GetOptionGroupLocaleID(Setting.PowerGroup), "Power Generation Multipliers (1x - 1000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.WaterGroup), "Water & Sewage Capacity Multipliers (1x - 1000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.GarbageGroup), "Garbage Processing & Storage Multipliers (1x - 1000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.OpGroup), "Overpowered Mode" },
                { _setting.GetOptionGroupLocaleID(Setting.ActionsGroup), "Reset" },

                // Power Labels & Descriptions
                { _setting.GetOptionLabelLocaleID(nameof(Setting.BasePowerMultiplier)), "Fuel & Nuclear Power Plants" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.BasePowerMultiplier)), "Multiplies base electricity output for coal, gas, oil, and nuclear power plants." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.WindPowerMultiplier)), "Wind Turbines" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.WindPowerMultiplier)), "Multiplies electricity output for wind turbines." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.SolarPowerMultiplier)), "Solar Power Plants" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.SolarPowerMultiplier)), "Multiplies electricity output for solar power plants." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.HydroPowerMultiplier)), "Hydroelectric Dams" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.HydroPowerMultiplier)), "Multiplies electricity production and capacity factors for hydroelectric dams." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.GeothermalPowerMultiplier)), "Geothermal Power Plants" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.GeothermalPowerMultiplier)), "Multiplies electricity output for groundwater/geothermal power plants." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.GarbagePowerMultiplier)), "Incinerator Power Output" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.GarbagePowerMultiplier)), "Multiplies electricity generated per unit of burned garbage in incinerators." },

                // Water & Sewage Labels & Descriptions
                { _setting.GetOptionLabelLocaleID(nameof(Setting.WaterPumpingMultiplier)), "Water Pumping Stations & Towers" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.WaterPumpingMultiplier)), "Multiplies fresh water output capacity for surface water pumps, groundwater pumps, and water towers." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.SewageOutletMultiplier)), "Sewage Outlets & Treatment Plants" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.SewageOutletMultiplier)), "Multiplies sewage processing and discharge capacity for sewage outlets and wastewater treatment plants." },

                // Garbage Labels & Descriptions
                { _setting.GetOptionLabelLocaleID(nameof(Setting.GarbageProcessingMultiplier)), "Garbage Processing Speed" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.GarbageProcessingMultiplier)), "Multiplies waste processing speed across incinerators, recycling centers, landfills, and industrial waste sites." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.GarbageStorageMultiplier)), "Garbage Storage Capacity" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.GarbageStorageMultiplier)), "Multiplies garbage storage capacity across landfills, incinerators, recycling centers, and storage extensions." },

                // Overpowered Mode
                { _setting.GetOptionLabelLocaleID(nameof(Setting.MaxEverything)), "Max Everything (1,000,000 + 100% efficiency)" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.MaxEverything)), "Overrides every multiplier above: sets all power, water, sewage and garbage output/capacity to 1,000,000 and forces efficiency to 100%. Turn off to return to the per-slider multipliers." },

                // Reset Buttons
                { _setting.GetOptionLabelLocaleID(nameof(Setting.ResetToDefaults)), "Reset All to Default (10x)" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.ResetToDefaults)), "Resets every power, water, sewage, and garbage multiplier back to 10x." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.ResetToVanilla)), "Reset All to Vanilla (1x)" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.ResetToVanilla)), "Sets every multiplier to 1x to restore unmodded output values." }
            };
        }

        public void Unload() { }
    }
}