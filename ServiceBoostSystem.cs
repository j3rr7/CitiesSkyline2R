using Game;
using Game.Prefabs;
using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace CitiesSkyline2R
{
    public partial class ServiceBoostSystem : GameSystemBase
    {
        private const int MaxOutputValue = int.MaxValue;
        private const int MaxSliderMultiplier = 1_000_000;
        private const float MaxFloatValue = float.MaxValue;
        private const float MinDuration = 0.01f;

        private struct OriginalServiceValues
        {
            public int HospitalAmbulance;
            public int HospitalHelicopter;
            public int HospitalPatient;
            public int HospitalTreatment;

            public int DeathcareHearse;
            public int DeathcareStorage;
            public float DeathcareProcessing;

            public int ShelterCapacity;
            public int ShelterVehicle;

            public int FireStationEngine;
            public int FireStationHelicopter;
            public int FireStationDisaster;
            public float FireStationEfficiency;

            public float FireEngineRate;
            public float FireEngineSpread;
            public float FireEngineCapacity;
            public float FireEngineClearDuration;

            public int PoliceStationPatrolCar;
            public int PoliceStationHelicopter;
            public int PoliceStationJail;

            public int PrisonVan;
            public int PrisonerCapacity;

            public int PoliceCarCriminal;
            public float PoliceCarReduction;

            public int SchoolStudents;

            public int PublicTransportPassengers;
            public float PublicTransportRange;

            public float StopComfort;
            public float StopLoading;
            public float StopAccessDistance;
            public float StopBoardingTime;

            public int DepotVehicle;
            public float DepotProductionDuration;
            public float DepotMaintenanceDuration;

            public float StationComfort;
            public float CargoStationWork;

            public int PostVanCapacity;
            public int PostTruckCapacity;
            public int PostMailCapacity;
            public int PostSortingRate;
            public int PostVanMail;
            public int MailBoxMail;

            public int MaintenanceDepotVehicle;
            public float MaintenanceDepotEfficiency;
            public int MaintenanceVehicleCapacity;
            public int MaintenanceVehicleRate;

            public int Attractiveness;
            public int LeisureEfficiency;
            public float TelecomRange;
            public float TelecomNetwork;
            public float PollutionGround;
            public float PollutionAir;
            public float PollutionNoise;
            public int DeliveryCargo;
            public float TrafficSpawnRate;
            public float ParkingComfort;
            public int ParkingCapacity;
            public int BatteryCapacity;
            public int BatteryPower;
            public int GarbageTruckCapacity;
            public int GarbageTruckUnload;
        }

        private struct AppliedMultipliers : IEquatable<AppliedMultipliers>
        {
            public bool MaxEverything;
            public int Hospital;
            public int Deathcare;
            public int Shelter;
            public int FireStation;
            public int FireEngine;
            public int PoliceStation;
            public int Prison;
            public int PoliceCar;
            public int School;
            public int PublicTransport;
            public int TransportStop;
            public int TransportDepot;
            public int TransportStation;
            public int CargoStation;
            public int PostFacility;
            public int PostVan;
            public int MailBox;
            public int MaintenanceDepot;
            public int MaintenanceVehicle;
            public int Attraction;
            public int Leisure;
            public int Telecom;
            public int Pollution;
            public int Delivery;
            public int Traffic;
            public int Parking;
            public int Battery;
            public int GarbageTruck;

            public bool Equals(AppliedMultipliers other)
            {
                return MaxEverything == other.MaxEverything
                    && Hospital == other.Hospital
                    && Deathcare == other.Deathcare
                    && Shelter == other.Shelter
                    && FireStation == other.FireStation
                    && FireEngine == other.FireEngine
                    && PoliceStation == other.PoliceStation
                    && Prison == other.Prison
                    && PoliceCar == other.PoliceCar
                    && School == other.School
                    && PublicTransport == other.PublicTransport
                    && TransportStop == other.TransportStop
                    && TransportDepot == other.TransportDepot
                    && TransportStation == other.TransportStation
                    && CargoStation == other.CargoStation
                    && PostFacility == other.PostFacility
                    && PostVan == other.PostVan
                    && MailBox == other.MailBox
                    && MaintenanceDepot == other.MaintenanceDepot
                    && MaintenanceVehicle == other.MaintenanceVehicle
                    && Attraction == other.Attraction
                    && Leisure == other.Leisure
                    && Telecom == other.Telecom
                    && Pollution == other.Pollution
                    && Delivery == other.Delivery
                    && Traffic == other.Traffic
                    && Parking == other.Parking
                    && Battery == other.Battery
                    && GarbageTruck == other.GarbageTruck;
            }
        }

        private EntityQuery _servicePrefabQuery;
        private readonly Dictionary<Entity, OriginalServiceValues> _originalStats = new Dictionary<Entity, OriginalServiceValues>();
        private AppliedMultipliers _lastApplied;
        private bool _hasAppliedOnce;

        protected override void OnCreate()
        {
            base.OnCreate();

            _servicePrefabQuery = GetEntityQuery(new EntityQueryDesc
            {
                Any = new[]
                {
                    ComponentType.ReadWrite<HospitalData>(),
                    ComponentType.ReadWrite<DeathcareFacilityData>(),
                    ComponentType.ReadWrite<EmergencyShelterData>(),
                    ComponentType.ReadWrite<FireStationData>(),
                    ComponentType.ReadWrite<FireEngineData>(),
                    ComponentType.ReadWrite<PoliceStationData>(),
                    ComponentType.ReadWrite<PrisonData>(),
                    ComponentType.ReadWrite<PoliceCarData>(),
                    ComponentType.ReadWrite<SchoolData>(),
                    ComponentType.ReadWrite<PublicTransportVehicleData>(),
                    ComponentType.ReadWrite<TransportStopData>(),
                    ComponentType.ReadWrite<TransportDepotData>(),
                    ComponentType.ReadWrite<TransportStationData>(),
                    ComponentType.ReadWrite<CargoTransportStationData>(),
                    ComponentType.ReadWrite<PostFacilityData>(),
                    ComponentType.ReadWrite<PostVanData>(),
                    ComponentType.ReadWrite<MailBoxData>(),
                    ComponentType.ReadWrite<MaintenanceDepotData>(),
                    ComponentType.ReadWrite<MaintenanceVehicleData>(),
                    ComponentType.ReadWrite<AttractionData>(),
                    ComponentType.ReadWrite<LeisureProviderData>(),
                    ComponentType.ReadWrite<TelecomFacilityData>(),
                    ComponentType.ReadWrite<PollutionData>(),
                    ComponentType.ReadWrite<DeliveryTruckData>(),
                    ComponentType.ReadWrite<TrafficSpawnerData>(),
                    ComponentType.ReadWrite<ParkingFacilityData>(),
                    ComponentType.ReadWrite<BatteryData>(),
                    ComponentType.ReadWrite<GarbageTruckData>()
                }
            });

            RequireForUpdate(_servicePrefabQuery);
        }

        protected override void OnUpdate()
        {
            if (Mod.Settings == null)
                return;

            var current = new AppliedMultipliers
            {
                MaxEverything = Mod.Settings.MaxEverything,
                Hospital = Clamp(Mod.Settings.HospitalMultiplier),
                Deathcare = Clamp(Mod.Settings.DeathcareMultiplier),
                Shelter = Clamp(Mod.Settings.ShelterMultiplier),
                FireStation = Clamp(Mod.Settings.FireStationMultiplier),
                FireEngine = Clamp(Mod.Settings.FireEngineMultiplier),
                PoliceStation = Clamp(Mod.Settings.PoliceStationMultiplier),
                Prison = Clamp(Mod.Settings.PrisonMultiplier),
                PoliceCar = Clamp(Mod.Settings.PoliceCarMultiplier),
                School = Clamp(Mod.Settings.SchoolMultiplier),
                PublicTransport = Clamp(Mod.Settings.PublicTransportMultiplier),
                TransportStop = Clamp(Mod.Settings.TransportStopMultiplier),
                TransportDepot = Clamp(Mod.Settings.TransportDepotMultiplier),
                TransportStation = Clamp(Mod.Settings.TransportStationMultiplier),
                CargoStation = Clamp(Mod.Settings.CargoStationMultiplier),
                PostFacility = Clamp(Mod.Settings.PostFacilityMultiplier),
                PostVan = Clamp(Mod.Settings.PostVanMultiplier),
                MailBox = Clamp(Mod.Settings.MailBoxMultiplier),
                MaintenanceDepot = Clamp(Mod.Settings.MaintenanceDepotMultiplier),
                MaintenanceVehicle = Clamp(Mod.Settings.MaintenanceVehicleMultiplier),
                Attraction = Clamp(Mod.Settings.AttractionMultiplier),
                Leisure = Clamp(Mod.Settings.LeisureProviderMultiplier),
                Telecom = Clamp(Mod.Settings.TelecomMultiplier),
                Pollution = Clamp(Mod.Settings.PollutionMultiplier),
                Delivery = Clamp(Mod.Settings.DeliveryTruckMultiplier),
                Traffic = Clamp(Mod.Settings.TrafficSpawnerMultiplier),
                Parking = Clamp(Mod.Settings.ParkingMultiplier),
                Battery = Clamp(Mod.Settings.BatteryMultiplier),
                GarbageTruck = Clamp(Mod.Settings.GarbageTruckMultiplier)
            };

            int currentPrefabCount = _servicePrefabQuery.CalculateEntityCount();

            if (_hasAppliedOnce && current.Equals(_lastApplied) && currentPrefabCount == _originalStats.Count)
                return;

            using var entities = _servicePrefabQuery.ToEntityArray(Allocator.Temp);

            foreach (Entity entity in entities)
            {
                if (!_originalStats.TryGetValue(entity, out OriginalServiceValues orig))
                {
                    orig = CaptureOriginalValues(entity);
                    _originalStats[entity] = orig;
                }

                ApplyMultipliers(entity, orig, current);
            }

            _lastApplied = current;
            _hasAppliedOnce = true;
            Mod.log.Info($"Applied service multipliers to {entities.Length} prefabs ({(current.MaxEverything ? "MAX" : "multiplier")} mode).");
        }

        private static int Clamp(int value) => Mathf.Clamp(value, 1, MaxSliderMultiplier);

        private OriginalServiceValues CaptureOriginalValues(Entity entity)
        {
            var orig = new OriginalServiceValues();

            if (EntityManager.HasComponent<HospitalData>(entity))
            {
                var c = EntityManager.GetComponentData<HospitalData>(entity);
                orig.HospitalAmbulance = c.m_AmbulanceCapacity;
                orig.HospitalHelicopter = c.m_MedicalHelicopterCapacity;
                orig.HospitalPatient = c.m_PatientCapacity;
                orig.HospitalTreatment = c.m_TreatmentBonus;
            }

            if (EntityManager.HasComponent<DeathcareFacilityData>(entity))
            {
                var c = EntityManager.GetComponentData<DeathcareFacilityData>(entity);
                orig.DeathcareHearse = c.m_HearseCapacity;
                orig.DeathcareStorage = c.m_StorageCapacity;
                orig.DeathcareProcessing = c.m_ProcessingRate;
            }

            if (EntityManager.HasComponent<EmergencyShelterData>(entity))
            {
                var c = EntityManager.GetComponentData<EmergencyShelterData>(entity);
                orig.ShelterCapacity = c.m_ShelterCapacity;
                orig.ShelterVehicle = c.m_VehicleCapacity;
            }

            if (EntityManager.HasComponent<FireStationData>(entity))
            {
                var c = EntityManager.GetComponentData<FireStationData>(entity);
                orig.FireStationEngine = c.m_FireEngineCapacity;
                orig.FireStationHelicopter = c.m_FireHelicopterCapacity;
                orig.FireStationDisaster = c.m_DisasterResponseCapacity;
                orig.FireStationEfficiency = c.m_VehicleEfficiency;
            }

            if (EntityManager.HasComponent<FireEngineData>(entity))
            {
                var c = EntityManager.GetComponentData<FireEngineData>(entity);
                orig.FireEngineRate = c.m_ExtinguishingRate;
                orig.FireEngineSpread = c.m_ExtinguishingSpread;
                orig.FireEngineCapacity = c.m_ExtinguishingCapacity;
                orig.FireEngineClearDuration = c.m_DestroyedClearDuration;
            }

            if (EntityManager.HasComponent<PoliceStationData>(entity))
            {
                var c = EntityManager.GetComponentData<PoliceStationData>(entity);
                orig.PoliceStationPatrolCar = c.m_PatrolCarCapacity;
                orig.PoliceStationHelicopter = c.m_PoliceHelicopterCapacity;
                orig.PoliceStationJail = c.m_JailCapacity;
            }

            if (EntityManager.HasComponent<PrisonData>(entity))
            {
                var c = EntityManager.GetComponentData<PrisonData>(entity);
                orig.PrisonVan = c.m_PrisonVanCapacity;
                orig.PrisonerCapacity = c.m_PrisonerCapacity;
            }

            if (EntityManager.HasComponent<PoliceCarData>(entity))
            {
                var c = EntityManager.GetComponentData<PoliceCarData>(entity);
                orig.PoliceCarCriminal = c.m_CriminalCapacity;
                orig.PoliceCarReduction = c.m_CrimeReductionRate;
            }

            if (EntityManager.HasComponent<SchoolData>(entity))
                orig.SchoolStudents = EntityManager.GetComponentData<SchoolData>(entity).m_StudentCapacity;

            if (EntityManager.HasComponent<PublicTransportVehicleData>(entity))
            {
                var c = EntityManager.GetComponentData<PublicTransportVehicleData>(entity);
                orig.PublicTransportPassengers = c.m_PassengerCapacity;
                orig.PublicTransportRange = c.m_MaintenanceRange;
            }

            if (EntityManager.HasComponent<TransportStopData>(entity))
            {
                var c = EntityManager.GetComponentData<TransportStopData>(entity);
                orig.StopComfort = c.m_ComfortFactor;
                orig.StopLoading = c.m_LoadingFactor;
                orig.StopAccessDistance = c.m_AccessDistance;
                orig.StopBoardingTime = c.m_BoardingTime;
            }

            if (EntityManager.HasComponent<TransportDepotData>(entity))
            {
                var c = EntityManager.GetComponentData<TransportDepotData>(entity);
                orig.DepotVehicle = c.m_VehicleCapacity;
                orig.DepotProductionDuration = c.m_ProductionDuration;
                orig.DepotMaintenanceDuration = c.m_MaintenanceDuration;
            }

            if (EntityManager.HasComponent<TransportStationData>(entity))
                orig.StationComfort = EntityManager.GetComponentData<TransportStationData>(entity).m_ComfortFactor;

            if (EntityManager.HasComponent<CargoTransportStationData>(entity))
                orig.CargoStationWork = EntityManager.GetComponentData<CargoTransportStationData>(entity).m_WorkMultiplier;

            if (EntityManager.HasComponent<PostFacilityData>(entity))
            {
                var c = EntityManager.GetComponentData<PostFacilityData>(entity);
                orig.PostVanCapacity = c.m_PostVanCapacity;
                orig.PostTruckCapacity = c.m_PostTruckCapacity;
                orig.PostMailCapacity = c.m_MailCapacity;
                orig.PostSortingRate = c.m_SortingRate;
            }

            if (EntityManager.HasComponent<PostVanData>(entity))
                orig.PostVanMail = EntityManager.GetComponentData<PostVanData>(entity).m_MailCapacity;

            if (EntityManager.HasComponent<MailBoxData>(entity))
                orig.MailBoxMail = EntityManager.GetComponentData<MailBoxData>(entity).m_MailCapacity;

            if (EntityManager.HasComponent<MaintenanceDepotData>(entity))
            {
                var c = EntityManager.GetComponentData<MaintenanceDepotData>(entity);
                orig.MaintenanceDepotVehicle = c.m_VehicleCapacity;
                orig.MaintenanceDepotEfficiency = c.m_VehicleEfficiency;
            }

            if (EntityManager.HasComponent<MaintenanceVehicleData>(entity))
            {
                var c = EntityManager.GetComponentData<MaintenanceVehicleData>(entity);
                orig.MaintenanceVehicleCapacity = c.m_MaintenanceCapacity;
                orig.MaintenanceVehicleRate = c.m_MaintenanceRate;
            }

            if (EntityManager.HasComponent<AttractionData>(entity))
                orig.Attractiveness = EntityManager.GetComponentData<AttractionData>(entity).m_Attractiveness;

            if (EntityManager.HasComponent<LeisureProviderData>(entity))
                orig.LeisureEfficiency = EntityManager.GetComponentData<LeisureProviderData>(entity).m_Efficiency;

            if (EntityManager.HasComponent<TelecomFacilityData>(entity))
            {
                var c = EntityManager.GetComponentData<TelecomFacilityData>(entity);
                orig.TelecomRange = c.m_Range;
                orig.TelecomNetwork = c.m_NetworkCapacity;
            }

            if (EntityManager.HasComponent<PollutionData>(entity))
            {
                var c = EntityManager.GetComponentData<PollutionData>(entity);
                orig.PollutionGround = c.m_GroundPollution;
                orig.PollutionAir = c.m_AirPollution;
                orig.PollutionNoise = c.m_NoisePollution;
            }

            if (EntityManager.HasComponent<DeliveryTruckData>(entity))
                orig.DeliveryCargo = EntityManager.GetComponentData<DeliveryTruckData>(entity).m_CargoCapacity;

            if (EntityManager.HasComponent<TrafficSpawnerData>(entity))
                orig.TrafficSpawnRate = EntityManager.GetComponentData<TrafficSpawnerData>(entity).m_SpawnRate;

            if (EntityManager.HasComponent<ParkingFacilityData>(entity))
            {
                var c = EntityManager.GetComponentData<ParkingFacilityData>(entity);
                orig.ParkingComfort = c.m_ComfortFactor;
                orig.ParkingCapacity = c.m_GarageMarkerCapacity;
            }

            if (EntityManager.HasComponent<BatteryData>(entity))
            {
                var c = EntityManager.GetComponentData<BatteryData>(entity);
                orig.BatteryCapacity = c.m_Capacity;
                orig.BatteryPower = c.m_PowerOutput;
            }

            if (EntityManager.HasComponent<GarbageTruckData>(entity))
            {
                var c = EntityManager.GetComponentData<GarbageTruckData>(entity);
                orig.GarbageTruckCapacity = c.m_GarbageCapacity;
                orig.GarbageTruckUnload = c.m_UnloadRate;
            }

            return orig;
        }

        private void ApplyMultipliers(Entity entity, OriginalServiceValues orig, AppliedMultipliers m)
        {
            bool max = m.MaxEverything;

            if (EntityManager.HasComponent<HospitalData>(entity))
            {
                var c = EntityManager.GetComponentData<HospitalData>(entity);
                c.m_AmbulanceCapacity = max ? MaxOutputValue : ScaleInt(orig.HospitalAmbulance, m.Hospital);
                c.m_MedicalHelicopterCapacity = max ? MaxOutputValue : ScaleInt(orig.HospitalHelicopter, m.Hospital);
                c.m_PatientCapacity = max ? MaxOutputValue : ScaleInt(orig.HospitalPatient, m.Hospital);
                c.m_TreatmentBonus = max ? MaxOutputValue : ScaleInt(orig.HospitalTreatment, m.Hospital);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<DeathcareFacilityData>(entity))
            {
                var c = EntityManager.GetComponentData<DeathcareFacilityData>(entity);
                c.m_HearseCapacity = max ? MaxOutputValue : ScaleInt(orig.DeathcareHearse, m.Deathcare);
                c.m_StorageCapacity = max ? MaxOutputValue : ScaleInt(orig.DeathcareStorage, m.Deathcare);
                c.m_ProcessingRate = max ? MaxFloatValue : ScaleFloat(orig.DeathcareProcessing, m.Deathcare);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<EmergencyShelterData>(entity))
            {
                var c = EntityManager.GetComponentData<EmergencyShelterData>(entity);
                c.m_ShelterCapacity = max ? MaxOutputValue : ScaleInt(orig.ShelterCapacity, m.Shelter);
                c.m_VehicleCapacity = max ? MaxOutputValue : ScaleInt(orig.ShelterVehicle, m.Shelter);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<FireStationData>(entity))
            {
                var c = EntityManager.GetComponentData<FireStationData>(entity);
                c.m_FireEngineCapacity = max ? MaxOutputValue : ScaleInt(orig.FireStationEngine, m.FireStation);
                c.m_FireHelicopterCapacity = max ? MaxOutputValue : ScaleInt(orig.FireStationHelicopter, m.FireStation);
                c.m_DisasterResponseCapacity = max ? MaxOutputValue : ScaleInt(orig.FireStationDisaster, m.FireStation);
                c.m_VehicleEfficiency = max ? 1f : Math.Min(orig.FireStationEfficiency * m.FireStation, MaxFloatValue);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<FireEngineData>(entity))
            {
                var c = EntityManager.GetComponentData<FireEngineData>(entity);
                c.m_ExtinguishingRate = max ? MaxFloatValue : ScaleFloat(orig.FireEngineRate, m.FireEngine);
                c.m_ExtinguishingSpread = max ? MaxFloatValue : ScaleFloat(orig.FireEngineSpread, m.FireEngine);
                c.m_ExtinguishingCapacity = max ? MaxFloatValue : ScaleFloat(orig.FireEngineCapacity, m.FireEngine);
                c.m_DestroyedClearDuration = max ? MinDuration : Math.Min(orig.FireEngineClearDuration * m.FireEngine, MaxFloatValue);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<PoliceStationData>(entity))
            {
                var c = EntityManager.GetComponentData<PoliceStationData>(entity);
                c.m_PatrolCarCapacity = max ? MaxOutputValue : ScaleInt(orig.PoliceStationPatrolCar, m.PoliceStation);
                c.m_PoliceHelicopterCapacity = max ? MaxOutputValue : ScaleInt(orig.PoliceStationHelicopter, m.PoliceStation);
                c.m_JailCapacity = max ? MaxOutputValue : ScaleInt(orig.PoliceStationJail, m.PoliceStation);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<PrisonData>(entity))
            {
                var c = EntityManager.GetComponentData<PrisonData>(entity);
                c.m_PrisonVanCapacity = max ? MaxOutputValue : ScaleInt(orig.PrisonVan, m.Prison);
                c.m_PrisonerCapacity = max ? MaxOutputValue : ScaleInt(orig.PrisonerCapacity, m.Prison);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<PoliceCarData>(entity))
            {
                var c = EntityManager.GetComponentData<PoliceCarData>(entity);
                c.m_CriminalCapacity = max ? MaxOutputValue : ScaleInt(orig.PoliceCarCriminal, m.PoliceCar);
                c.m_CrimeReductionRate = max ? MaxFloatValue : ScaleFloat(orig.PoliceCarReduction, m.PoliceCar);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<SchoolData>(entity))
            {
                var c = EntityManager.GetComponentData<SchoolData>(entity);
                c.m_StudentCapacity = max ? MaxOutputValue : ScaleInt(orig.SchoolStudents, m.School);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<PublicTransportVehicleData>(entity))
            {
                var c = EntityManager.GetComponentData<PublicTransportVehicleData>(entity);
                c.m_PassengerCapacity = max ? MaxOutputValue : ScaleInt(orig.PublicTransportPassengers, m.PublicTransport);
                c.m_MaintenanceRange = max ? MaxFloatValue : ScaleFloat(orig.PublicTransportRange, m.PublicTransport);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<TransportStopData>(entity))
            {
                var c = EntityManager.GetComponentData<TransportStopData>(entity);
                c.m_ComfortFactor = max ? MaxFloatValue : ScaleFloat(orig.StopComfort, m.TransportStop);
                c.m_LoadingFactor = max ? MaxFloatValue : ScaleFloat(orig.StopLoading, m.TransportStop);
                c.m_AccessDistance = max ? MaxFloatValue : ScaleFloat(orig.StopAccessDistance, m.TransportStop);
                c.m_BoardingTime = max ? MinDuration : Math.Min(orig.StopBoardingTime * m.TransportStop, MaxFloatValue);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<TransportDepotData>(entity))
            {
                var c = EntityManager.GetComponentData<TransportDepotData>(entity);
                c.m_VehicleCapacity = max ? MaxOutputValue : ScaleInt(orig.DepotVehicle, m.TransportDepot);
                c.m_ProductionDuration = max ? MinDuration : Math.Min(orig.DepotProductionDuration * m.TransportDepot, MaxFloatValue);
                c.m_MaintenanceDuration = max ? MinDuration : Math.Min(orig.DepotMaintenanceDuration * m.TransportDepot, MaxFloatValue);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<TransportStationData>(entity))
            {
                var c = EntityManager.GetComponentData<TransportStationData>(entity);
                c.m_ComfortFactor = max ? MaxFloatValue : ScaleFloat(orig.StationComfort, m.TransportStation);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<CargoTransportStationData>(entity))
            {
                var c = EntityManager.GetComponentData<CargoTransportStationData>(entity);
                c.m_WorkMultiplier = max ? MaxFloatValue : ScaleFloat(orig.CargoStationWork, m.CargoStation);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<PostFacilityData>(entity))
            {
                var c = EntityManager.GetComponentData<PostFacilityData>(entity);
                c.m_PostVanCapacity = max ? MaxOutputValue : ScaleInt(orig.PostVanCapacity, m.PostFacility);
                c.m_PostTruckCapacity = max ? MaxOutputValue : ScaleInt(orig.PostTruckCapacity, m.PostFacility);
                c.m_MailCapacity = max ? MaxOutputValue : ScaleInt(orig.PostMailCapacity, m.PostFacility);
                c.m_SortingRate = max ? MaxOutputValue : ScaleInt(orig.PostSortingRate, m.PostFacility);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<PostVanData>(entity))
            {
                var c = EntityManager.GetComponentData<PostVanData>(entity);
                c.m_MailCapacity = max ? MaxOutputValue : ScaleInt(orig.PostVanMail, m.PostVan);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<MailBoxData>(entity))
            {
                var c = EntityManager.GetComponentData<MailBoxData>(entity);
                c.m_MailCapacity = max ? MaxOutputValue : ScaleInt(orig.MailBoxMail, m.MailBox);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<MaintenanceDepotData>(entity))
            {
                var c = EntityManager.GetComponentData<MaintenanceDepotData>(entity);
                c.m_VehicleCapacity = max ? MaxOutputValue : ScaleInt(orig.MaintenanceDepotVehicle, m.MaintenanceDepot);
                c.m_VehicleEfficiency = max ? 1f : Math.Min(orig.MaintenanceDepotEfficiency * m.MaintenanceDepot, MaxFloatValue);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<MaintenanceVehicleData>(entity))
            {
                var c = EntityManager.GetComponentData<MaintenanceVehicleData>(entity);
                c.m_MaintenanceCapacity = max ? MaxOutputValue : ScaleInt(orig.MaintenanceVehicleCapacity, m.MaintenanceVehicle);
                c.m_MaintenanceRate = max ? MaxOutputValue : ScaleInt(orig.MaintenanceVehicleRate, m.MaintenanceVehicle);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<AttractionData>(entity))
            {
                var c = EntityManager.GetComponentData<AttractionData>(entity);
                c.m_Attractiveness = max ? MaxOutputValue : ScaleInt(orig.Attractiveness, m.Attraction);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<LeisureProviderData>(entity))
            {
                var c = EntityManager.GetComponentData<LeisureProviderData>(entity);
                c.m_Efficiency = max ? MaxOutputValue : ScaleInt(orig.LeisureEfficiency, m.Leisure);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<TelecomFacilityData>(entity))
            {
                var c = EntityManager.GetComponentData<TelecomFacilityData>(entity);
                c.m_Range = max ? MaxFloatValue : ScaleFloat(orig.TelecomRange, m.Telecom);
                c.m_NetworkCapacity = max ? MaxFloatValue : ScaleFloat(orig.TelecomNetwork, m.Telecom);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<PollutionData>(entity))
            {
                // Higher multiplier means less pollution, so divide (except in MAX mode, where it is zeroed).
                var c = EntityManager.GetComponentData<PollutionData>(entity);
                c.m_GroundPollution = max ? 0f : orig.PollutionGround / m.Pollution;
                c.m_AirPollution = max ? 0f : orig.PollutionAir / m.Pollution;
                c.m_NoisePollution = max ? 0f : orig.PollutionNoise / m.Pollution;
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<DeliveryTruckData>(entity))
            {
                var c = EntityManager.GetComponentData<DeliveryTruckData>(entity);
                c.m_CargoCapacity = max ? MaxOutputValue : ScaleInt(orig.DeliveryCargo, m.Delivery);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<TrafficSpawnerData>(entity))
            {
                var c = EntityManager.GetComponentData<TrafficSpawnerData>(entity);
                c.m_SpawnRate = max ? MaxFloatValue : ScaleFloat(orig.TrafficSpawnRate, m.Traffic);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<ParkingFacilityData>(entity))
            {
                var c = EntityManager.GetComponentData<ParkingFacilityData>(entity);
                c.m_ComfortFactor = max ? MaxFloatValue : ScaleFloat(orig.ParkingComfort, m.Parking);
                c.m_GarageMarkerCapacity = max ? MaxOutputValue : ScaleInt(orig.ParkingCapacity, m.Parking);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<BatteryData>(entity))
            {
                var c = EntityManager.GetComponentData<BatteryData>(entity);
                c.m_Capacity = max ? MaxOutputValue : ScaleInt(orig.BatteryCapacity, m.Battery);
                c.m_PowerOutput = max ? MaxOutputValue : ScaleInt(orig.BatteryPower, m.Battery);
                EntityManager.SetComponentData(entity, c);
            }

            if (EntityManager.HasComponent<GarbageTruckData>(entity))
            {
                var c = EntityManager.GetComponentData<GarbageTruckData>(entity);
                c.m_GarbageCapacity = max ? MaxOutputValue : ScaleInt(orig.GarbageTruckCapacity, m.GarbageTruck);
                c.m_UnloadRate = max ? MaxOutputValue : ScaleInt(orig.GarbageTruckUnload, m.GarbageTruck);
                EntityManager.SetComponentData(entity, c);
            }
        }

        private static int ScaleInt(int baseValue, int multiplier)
        {
            return (int)Math.Min((long)baseValue * multiplier, int.MaxValue);
        }

        private static float ScaleFloat(float baseValue, int multiplier)
        {
            return Mathf.Min(baseValue * multiplier, MaxFloatValue);
        }
    }
}
