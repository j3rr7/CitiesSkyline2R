using System.Collections.Generic;
using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;

namespace CitiesSkyline2R
{
    [FileLocation(nameof(CitiesSkyline2R))]
    [SettingsUITabOrder(PowerTab, WaterTab, GarbageTab, HealthTab, FireTab, PoliceTab, EducationTab, TransportTab, PostTab, MaintenanceTab, CityTab)]
    [SettingsUIGroupOrder(PowerGroup, WaterGroup, GarbageGroup, HealthGroup, FireGroup, PoliceGroup, EducationGroup, TransportGroup, CargoGroup, PostGroup, MaintenanceGroup, CityServiceGroup, DeliveryGroup, OpGroup, ActionsGroup)]
    public class Setting : ModSetting
    {
        public const string PowerTab = "Power";
        public const string WaterTab = "Water";
        public const string GarbageTab = "Garbage";
        public const string HealthTab = "Health";
        public const string FireTab = "Fire";
        public const string PoliceTab = "Police";
        public const string EducationTab = "Education";
        public const string TransportTab = "Transport";
        public const string PostTab = "Post";
        public const string MaintenanceTab = "Maintenance";
        public const string CityTab = "City";

        public const string PowerGroup = "PowerGenerators";
        public const string WaterGroup = "WaterFacilities";
        public const string GarbageGroup = "GarbageFacilities";
        public const string HealthGroup = "HealthFacilities";
        public const string FireGroup = "FireFacilities";
        public const string PoliceGroup = "PoliceFacilities";
        public const string EducationGroup = "EducationFacilities";
        public const string TransportGroup = "TransportFacilities";
        public const string CargoGroup = "CargoFacilities";
        public const string PostGroup = "PostFacilities";
        public const string MaintenanceGroup = "MaintenanceFacilities";
        public const string CityServiceGroup = "CityServices";
        public const string DeliveryGroup = "DeliveryAndTraffic";
        public const string ActionsGroup = "Actions";
        public const string OpGroup = "Overpowered";

        public const int MinMultiplier = 1;
        public const int MaxMultiplier = 1_000_000;
        public const int DefaultMultiplier = 10;

        public Setting(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        /// <summary>
        /// Parses a typed multiplier, falling back to the default for invalid input and clamping to the supported range.
        /// </summary>
        public static int ParseMultiplier(string? text)
        {
            if (!long.TryParse(text?.Trim(), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out long value))
                return DefaultMultiplier;

            return (int)System.Math.Clamp(value, MinMultiplier, MaxMultiplier);
        }

        private void SetAllMultipliers(string value)
        {
            foreach (var property in typeof(Setting).GetProperties())
            {
                if (property.PropertyType == typeof(string) && property.CanWrite)
                    property.SetValue(this, value);
            }
        }

        // --- Power Inputs ---

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUITextInput]
        public string BasePowerMultiplier { get; set; } = "10";

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUITextInput]
        public string WindPowerMultiplier { get; set; } = "10";

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUITextInput]
        public string SolarPowerMultiplier { get; set; } = "10";

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUITextInput]
        public string HydroPowerMultiplier { get; set; } = "10";

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUITextInput]
        public string GeothermalPowerMultiplier { get; set; } = "10";

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUITextInput]
        public string GarbagePowerMultiplier { get; set; } = "10";

        // --- Water & Sewage Inputs ---

        [SettingsUISection(WaterTab, WaterGroup)]
        [SettingsUITextInput]
        public string WaterPumpingMultiplier { get; set; } = "10";

        [SettingsUISection(WaterTab, WaterGroup)]
        [SettingsUITextInput]
        public string SewageOutletMultiplier { get; set; } = "10";

        // --- Garbage Inputs ---

        [SettingsUISection(GarbageTab, GarbageGroup)]
        [SettingsUITextInput]
        public string GarbageProcessingMultiplier { get; set; } = "10";

        [SettingsUISection(GarbageTab, GarbageGroup)]
        [SettingsUITextInput]
        public string GarbageStorageMultiplier { get; set; } = "10";

        [SettingsUISection(GarbageTab, GarbageGroup)]
        [SettingsUITextInput]
        public string GarbageTruckMultiplier { get; set; } = "10";

        // --- Health Inputs ---

        [SettingsUISection(HealthTab, HealthGroup)]
        [SettingsUITextInput]
        public string HospitalMultiplier { get; set; } = "10";

        [SettingsUISection(HealthTab, HealthGroup)]
        [SettingsUITextInput]
        public string DeathcareMultiplier { get; set; } = "10";

        [SettingsUISection(HealthTab, HealthGroup)]
        [SettingsUITextInput]
        public string ShelterMultiplier { get; set; } = "10";

        // --- Fire Inputs ---

        [SettingsUISection(FireTab, FireGroup)]
        [SettingsUITextInput]
        public string FireStationMultiplier { get; set; } = "10";

        [SettingsUISection(FireTab, FireGroup)]
        [SettingsUITextInput]
        public string FireEngineMultiplier { get; set; } = "10";

        // --- Police Inputs ---

        [SettingsUISection(PoliceTab, PoliceGroup)]
        [SettingsUITextInput]
        public string PoliceStationMultiplier { get; set; } = "10";

        [SettingsUISection(PoliceTab, PoliceGroup)]
        [SettingsUITextInput]
        public string PrisonMultiplier { get; set; } = "10";

        [SettingsUISection(PoliceTab, PoliceGroup)]
        [SettingsUITextInput]
        public string PoliceCarMultiplier { get; set; } = "10";

        // --- Education Inputs ---

        [SettingsUISection(EducationTab, EducationGroup)]
        [SettingsUITextInput]
        public string SchoolMultiplier { get; set; } = "10";

        // --- Transport Inputs ---

        [SettingsUISection(TransportTab, TransportGroup)]
        [SettingsUITextInput]
        public string PublicTransportMultiplier { get; set; } = "10";

        [SettingsUISection(TransportTab, TransportGroup)]
        [SettingsUITextInput]
        public string TransportStopMultiplier { get; set; } = "10";

        [SettingsUISection(TransportTab, TransportGroup)]
        [SettingsUITextInput]
        public string TransportDepotMultiplier { get; set; } = "10";

        [SettingsUISection(TransportTab, TransportGroup)]
        [SettingsUITextInput]
        public string TransportStationMultiplier { get; set; } = "10";

        [SettingsUISection(TransportTab, CargoGroup)]
        [SettingsUITextInput]
        public string CargoStationMultiplier { get; set; } = "10";

        // --- Post Inputs ---

        [SettingsUISection(PostTab, PostGroup)]
        [SettingsUITextInput]
        public string PostFacilityMultiplier { get; set; } = "10";

        [SettingsUISection(PostTab, PostGroup)]
        [SettingsUITextInput]
        public string PostVanMultiplier { get; set; } = "10";

        [SettingsUISection(PostTab, PostGroup)]
        [SettingsUITextInput]
        public string MailBoxMultiplier { get; set; } = "10";

        // --- Maintenance Inputs ---

        [SettingsUISection(MaintenanceTab, MaintenanceGroup)]
        [SettingsUITextInput]
        public string MaintenanceDepotMultiplier { get; set; } = "10";

        [SettingsUISection(MaintenanceTab, MaintenanceGroup)]
        [SettingsUITextInput]
        public string MaintenanceVehicleMultiplier { get; set; } = "10";

        // --- City Inputs ---

        [SettingsUISection(CityTab, CityServiceGroup)]
        [SettingsUITextInput]
        public string AttractionMultiplier { get; set; } = "10";

        [SettingsUISection(CityTab, CityServiceGroup)]
        [SettingsUITextInput]
        public string LeisureProviderMultiplier { get; set; } = "10";

        [SettingsUISection(CityTab, CityServiceGroup)]
        [SettingsUITextInput]
        public string TelecomMultiplier { get; set; } = "10";

        [SettingsUISection(CityTab, CityServiceGroup)]
        [SettingsUITextInput]
        public string PollutionMultiplier { get; set; } = "10";

        [SettingsUISection(CityTab, CityServiceGroup)]
        [SettingsUITextInput]
        public string ParkingMultiplier { get; set; } = "10";

        [SettingsUISection(CityTab, CityServiceGroup)]
        [SettingsUITextInput]
        public string BatteryMultiplier { get; set; } = "10";

        [SettingsUISection(CityTab, DeliveryGroup)]
        [SettingsUITextInput]
        public string DeliveryTruckMultiplier { get; set; } = "10";

        [SettingsUISection(CityTab, DeliveryGroup)]
        [SettingsUITextInput]
        public string TrafficSpawnerMultiplier { get; set; } = "10";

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
                SetAllMultipliers("1");
                MaxEverything = false;
                ApplyAndSave();
            }
        }

        public override void SetDefaults()
        {
            SetAllMultipliers("10");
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
                { _setting.GetSettingsLocaleID(), "Utility & Service Multiplier" },

                // Tabs
                { _setting.GetOptionTabLocaleID(Setting.PowerTab), "Power" },
                { _setting.GetOptionTabLocaleID(Setting.WaterTab), "Water & Sewage" },
                { _setting.GetOptionTabLocaleID(Setting.GarbageTab), "Garbage" },
                { _setting.GetOptionTabLocaleID(Setting.HealthTab), "Health" },
                { _setting.GetOptionTabLocaleID(Setting.FireTab), "Fire" },
                { _setting.GetOptionTabLocaleID(Setting.PoliceTab), "Police" },
                { _setting.GetOptionTabLocaleID(Setting.EducationTab), "Education" },
                { _setting.GetOptionTabLocaleID(Setting.TransportTab), "Transport" },
                { _setting.GetOptionTabLocaleID(Setting.PostTab), "Post" },
                { _setting.GetOptionTabLocaleID(Setting.MaintenanceTab), "Maintenance" },
                { _setting.GetOptionTabLocaleID(Setting.CityTab), "City" },

                // Groups
                { _setting.GetOptionGroupLocaleID(Setting.PowerGroup), "Power Generation Multipliers (enter 1 - 1,000,000)" },
                { _setting.GetOptionGroupLocaleID(Setting.WaterGroup), "Water & Sewage Capacity Multipliers (enter 1 - 1,000,000)" },
                { _setting.GetOptionGroupLocaleID(Setting.GarbageGroup), "Garbage Processing & Storage Multipliers (enter 1 - 1,000,000)" },
                { _setting.GetOptionGroupLocaleID(Setting.HealthGroup), "Health & Deathcare Multipliers (enter 1 - 1,000,000)" },
                { _setting.GetOptionGroupLocaleID(Setting.FireGroup), "Fire & Disaster Multipliers (enter 1 - 1,000,000)" },
                { _setting.GetOptionGroupLocaleID(Setting.PoliceGroup), "Police & Prison Multipliers (enter 1 - 1,000,000)" },
                { _setting.GetOptionGroupLocaleID(Setting.EducationGroup), "Education Multipliers (enter 1 - 1,000,000)" },
                { _setting.GetOptionGroupLocaleID(Setting.TransportGroup), "Public Transport Multipliers (enter 1 - 1,000,000)" },
                { _setting.GetOptionGroupLocaleID(Setting.CargoGroup), "Cargo Multipliers (enter 1 - 1,000,000)" },
                { _setting.GetOptionGroupLocaleID(Setting.PostGroup), "Post Multipliers (enter 1 - 1,000,000)" },
                { _setting.GetOptionGroupLocaleID(Setting.MaintenanceGroup), "Maintenance Multipliers (enter 1 - 1,000,000)" },
                { _setting.GetOptionGroupLocaleID(Setting.CityServiceGroup), "City Service Multipliers (enter 1 - 1,000,000)" },
                { _setting.GetOptionGroupLocaleID(Setting.DeliveryGroup), "Delivery & Traffic Multipliers (enter 1 - 1,000,000)" },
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

                { _setting.GetOptionLabelLocaleID(nameof(Setting.GarbageTruckMultiplier)), "Garbage Trucks" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.GarbageTruckMultiplier)), "Multiplies garbage truck load capacity and unload rate." },

                // Health Labels & Descriptions
                { _setting.GetOptionLabelLocaleID(nameof(Setting.HospitalMultiplier)), "Hospitals" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.HospitalMultiplier)), "Multiplies ambulance, medical helicopter and patient capacity plus treatment bonus." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.DeathcareMultiplier)), "Deathcare Facilities" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.DeathcareMultiplier)), "Multiplies hearse and storage capacity plus body processing rate." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.ShelterMultiplier)), "Emergency Shelters" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.ShelterMultiplier)), "Multiplies shelter population and vehicle capacity." },

                // Fire Labels & Descriptions
                { _setting.GetOptionLabelLocaleID(nameof(Setting.FireStationMultiplier)), "Fire Stations" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.FireStationMultiplier)), "Multiplies fire engine, fire helicopter and disaster response capacity plus vehicle efficiency." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.FireEngineMultiplier)), "Fire Engines" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.FireEngineMultiplier)), "Multiplies extinguishing rate, spread and capacity, and reduces destroyed-building clear time." },

                // Police Labels & Descriptions
                { _setting.GetOptionLabelLocaleID(nameof(Setting.PoliceStationMultiplier)), "Police Stations" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.PoliceStationMultiplier)), "Multiplies patrol car, police helicopter and jail capacity." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.PrisonMultiplier)), "Prisons" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.PrisonMultiplier)), "Multiplies prison van and prisoner capacity." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.PoliceCarMultiplier)), "Police Cars" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.PoliceCarMultiplier)), "Multiplies criminal capacity and crime reduction rate." },

                // Education Labels & Descriptions
                { _setting.GetOptionLabelLocaleID(nameof(Setting.SchoolMultiplier)), "Schools & Universities" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.SchoolMultiplier)), "Multiplies student capacity for every school level." },

                // Transport Labels & Descriptions
                { _setting.GetOptionLabelLocaleID(nameof(Setting.PublicTransportMultiplier)), "Public Transport Vehicles" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.PublicTransportMultiplier)), "Multiplies passenger capacity and maintenance range for buses, trams, trains and other transit vehicles." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.TransportStopMultiplier)), "Transport Stops & Stations" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.TransportStopMultiplier)), "Multiplies comfort, loading factor and access distance, and reduces boarding time for transit stops." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.TransportDepotMultiplier)), "Transport Depots" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.TransportDepotMultiplier)), "Multiplies vehicle capacity and shortens production/maintenance durations." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.TransportStationMultiplier)), "Transport Stations" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.TransportStationMultiplier)), "Multiplies comfort factor for passenger stations." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.CargoStationMultiplier)), "Cargo Stations" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.CargoStationMultiplier)), "Multiplies cargo handling work rate at cargo terminals." },

                // Post Labels & Descriptions
                { _setting.GetOptionLabelLocaleID(nameof(Setting.PostFacilityMultiplier)), "Post Offices & Sorting Facilities" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.PostFacilityMultiplier)), "Multiplies post van, post truck and mail capacity plus sorting rate." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.PostVanMultiplier)), "Post Vans" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.PostVanMultiplier)), "Multiplies mail capacity of post vans." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.MailBoxMultiplier)), "Mailboxes" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.MailBoxMultiplier)), "Multiplies mail capacity of mailboxes." },

                // Maintenance Labels & Descriptions
                { _setting.GetOptionLabelLocaleID(nameof(Setting.MaintenanceDepotMultiplier)), "Maintenance Depots" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.MaintenanceDepotMultiplier)), "Multiplies maintenance vehicle capacity and efficiency." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.MaintenanceVehicleMultiplier)), "Maintenance Vehicles" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.MaintenanceVehicleMultiplier)), "Multiplies maintenance capacity and rate." },

                // City Labels & Descriptions
                { _setting.GetOptionLabelLocaleID(nameof(Setting.AttractionMultiplier)), "Attraction" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.AttractionMultiplier)), "Multiplies attractiveness of landmarks and attractions." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.LeisureProviderMultiplier)), "Leisure Providers" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.LeisureProviderMultiplier)), "Multiplies leisure efficiency of parks and recreation buildings." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.TelecomMultiplier)), "Telecom Facilities" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.TelecomMultiplier)), "Multiplies telecom range and network capacity." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.PollutionMultiplier)), "Pollution Reduction" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.PollutionMultiplier)), "Divides air, ground and noise pollution (higher multiplier = less pollution)." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.ParkingMultiplier)), "Parking Facilities" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.ParkingMultiplier)), "Multiplies parking capacity and comfort factor." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.BatteryMultiplier)), "Batteries" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.BatteryMultiplier)), "Multiplies battery storage capacity and power output." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.DeliveryTruckMultiplier)), "Delivery Trucks" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.DeliveryTruckMultiplier)), "Multiplies cargo capacity of delivery trucks." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.TrafficSpawnerMultiplier)), "Traffic Spawners" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.TrafficSpawnerMultiplier)), "Multiplies the vehicle spawn rate of traffic-spawner buildings." },

                // Overpowered Mode
                { _setting.GetOptionLabelLocaleID(nameof(Setting.MaxEverything)), "Max Everything (1,000,000 + 100% efficiency)" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.MaxEverything)), "Overrides every multiplier above: sets all capacities to 1,000,000, forces efficiency and purification to 100%, zeroes pollution and minifies durations. Turn off to return to the per-slider multipliers." },

                // Reset Buttons
                { _setting.GetOptionLabelLocaleID(nameof(Setting.ResetToDefaults)), "Reset All to Default (10x)" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.ResetToDefaults)), "Resets every multiplier back to 10x." },

                { _setting.GetOptionLabelLocaleID(nameof(Setting.ResetToVanilla)), "Reset All to Vanilla (1x)" },
                { _setting.GetOptionDescLocaleID(nameof(Setting.ResetToVanilla)), "Sets every multiplier to 1x to restore unmodded values." }
            };
        }

        public void Unload() { }
    }
}
