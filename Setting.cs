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

        public const int MaxMultiplier = 1_000_000;

        public Setting(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        // --- Power Sliders ---

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int BasePowerMultiplier { get; set; }

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int WindPowerMultiplier { get; set; }

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int SolarPowerMultiplier { get; set; }

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int HydroPowerMultiplier { get; set; }

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int GeothermalPowerMultiplier { get; set; }

        [SettingsUISection(PowerTab, PowerGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int GarbagePowerMultiplier { get; set; }

        // --- Water & Sewage Sliders ---

        [SettingsUISection(WaterTab, WaterGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int WaterPumpingMultiplier { get; set; }

        [SettingsUISection(WaterTab, WaterGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int SewageOutletMultiplier { get; set; }

        // --- Garbage Sliders ---

        [SettingsUISection(GarbageTab, GarbageGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int GarbageProcessingMultiplier { get; set; }

        [SettingsUISection(GarbageTab, GarbageGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int GarbageStorageMultiplier { get; set; }

        [SettingsUISection(GarbageTab, GarbageGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int GarbageTruckMultiplier { get; set; }

        // --- Health Sliders ---

        [SettingsUISection(HealthTab, HealthGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int HospitalMultiplier { get; set; }

        [SettingsUISection(HealthTab, HealthGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int DeathcareMultiplier { get; set; }

        [SettingsUISection(HealthTab, HealthGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int ShelterMultiplier { get; set; }

        // --- Fire Sliders ---

        [SettingsUISection(FireTab, FireGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int FireStationMultiplier { get; set; }

        [SettingsUISection(FireTab, FireGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int FireEngineMultiplier { get; set; }

        // --- Police Sliders ---

        [SettingsUISection(PoliceTab, PoliceGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int PoliceStationMultiplier { get; set; }

        [SettingsUISection(PoliceTab, PoliceGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int PrisonMultiplier { get; set; }

        [SettingsUISection(PoliceTab, PoliceGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int PoliceCarMultiplier { get; set; }

        // --- Education Sliders ---

        [SettingsUISection(EducationTab, EducationGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int SchoolMultiplier { get; set; }

        // --- Transport Sliders ---

        [SettingsUISection(TransportTab, TransportGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int PublicTransportMultiplier { get; set; }

        [SettingsUISection(TransportTab, TransportGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int TransportStopMultiplier { get; set; }

        [SettingsUISection(TransportTab, TransportGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int TransportDepotMultiplier { get; set; }

        [SettingsUISection(TransportTab, TransportGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int TransportStationMultiplier { get; set; }

        [SettingsUISection(TransportTab, CargoGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int CargoStationMultiplier { get; set; }

        // --- Post Sliders ---

        [SettingsUISection(PostTab, PostGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int PostFacilityMultiplier { get; set; }

        [SettingsUISection(PostTab, PostGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int PostVanMultiplier { get; set; }

        [SettingsUISection(PostTab, PostGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int MailBoxMultiplier { get; set; }

        // --- Maintenance Sliders ---

        [SettingsUISection(MaintenanceTab, MaintenanceGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int MaintenanceDepotMultiplier { get; set; }

        [SettingsUISection(MaintenanceTab, MaintenanceGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int MaintenanceVehicleMultiplier { get; set; }

        // --- City Sliders ---

        [SettingsUISection(CityTab, CityServiceGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int AttractionMultiplier { get; set; }

        [SettingsUISection(CityTab, CityServiceGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int LeisureProviderMultiplier { get; set; }

        [SettingsUISection(CityTab, CityServiceGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int TelecomMultiplier { get; set; }

        [SettingsUISection(CityTab, CityServiceGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int PollutionMultiplier { get; set; }

        [SettingsUISection(CityTab, CityServiceGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int ParkingMultiplier { get; set; }

        [SettingsUISection(CityTab, CityServiceGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int BatteryMultiplier { get; set; }

        [SettingsUISection(CityTab, DeliveryGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int DeliveryTruckMultiplier { get; set; }

        [SettingsUISection(CityTab, DeliveryGroup)]
        [SettingsUISlider(min = 10, max = MaxMultiplier, step = 10)]
        public int TrafficSpawnerMultiplier { get; set; }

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
                GarbageTruckMultiplier = 1;
                HospitalMultiplier = 1;
                DeathcareMultiplier = 1;
                ShelterMultiplier = 1;
                FireStationMultiplier = 1;
                FireEngineMultiplier = 1;
                PoliceStationMultiplier = 1;
                PrisonMultiplier = 1;
                PoliceCarMultiplier = 1;
                SchoolMultiplier = 1;
                PublicTransportMultiplier = 1;
                TransportStopMultiplier = 1;
                TransportDepotMultiplier = 1;
                TransportStationMultiplier = 1;
                CargoStationMultiplier = 1;
                PostFacilityMultiplier = 1;
                PostVanMultiplier = 1;
                MailBoxMultiplier = 1;
                MaintenanceDepotMultiplier = 1;
                MaintenanceVehicleMultiplier = 1;
                AttractionMultiplier = 1;
                LeisureProviderMultiplier = 1;
                TelecomMultiplier = 1;
                PollutionMultiplier = 1;
                ParkingMultiplier = 1;
                BatteryMultiplier = 1;
                DeliveryTruckMultiplier = 1;
                TrafficSpawnerMultiplier = 1;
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
            GarbageTruckMultiplier = 10;
            HospitalMultiplier = 10;
            DeathcareMultiplier = 10;
            ShelterMultiplier = 10;
            FireStationMultiplier = 10;
            FireEngineMultiplier = 10;
            PoliceStationMultiplier = 10;
            PrisonMultiplier = 10;
            PoliceCarMultiplier = 10;
            SchoolMultiplier = 10;
            PublicTransportMultiplier = 10;
            TransportStopMultiplier = 10;
            TransportDepotMultiplier = 10;
            TransportStationMultiplier = 10;
            CargoStationMultiplier = 10;
            PostFacilityMultiplier = 10;
            PostVanMultiplier = 10;
            MailBoxMultiplier = 10;
            MaintenanceDepotMultiplier = 10;
            MaintenanceVehicleMultiplier = 10;
            AttractionMultiplier = 10;
            LeisureProviderMultiplier = 10;
            TelecomMultiplier = 10;
            PollutionMultiplier = 10;
            ParkingMultiplier = 10;
            BatteryMultiplier = 10;
            DeliveryTruckMultiplier = 10;
            TrafficSpawnerMultiplier = 10;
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
                { _setting.GetOptionGroupLocaleID(Setting.PowerGroup), "Power Generation Multipliers (10x - 1,000,000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.WaterGroup), "Water & Sewage Capacity Multipliers (10x - 1,000,000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.GarbageGroup), "Garbage Processing & Storage Multipliers (10x - 1,000,000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.HealthGroup), "Health & Deathcare Multipliers (10x - 1,000,000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.FireGroup), "Fire & Disaster Multipliers (10x - 1,000,000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.PoliceGroup), "Police & Prison Multipliers (10x - 1,000,000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.EducationGroup), "Education Multipliers (10x - 1,000,000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.TransportGroup), "Public Transport Multipliers (10x - 1,000,000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.CargoGroup), "Cargo Multipliers (10x - 1,000,000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.PostGroup), "Post Multipliers (10x - 1,000,000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.MaintenanceGroup), "Maintenance Multipliers (10x - 1,000,000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.CityServiceGroup), "City Service Multipliers (10x - 1,000,000x)" },
                { _setting.GetOptionGroupLocaleID(Setting.DeliveryGroup), "Delivery & Traffic Multipliers (10x - 1,000,000x)" },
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
