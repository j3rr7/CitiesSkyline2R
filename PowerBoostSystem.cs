using Game;
using Game.Prefabs;
using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace CitiesSkyline2R
{
    public partial class PowerBoostSystem : GameSystemBase
    {
        private const int MaxOutputValue = int.MaxValue;
        private const int MaxSliderMultiplier = 1_000_000;
        private const float MaxWindEfficiencyThreshold = 0.01f;
        private const float MaxHydroFactor = float.MaxValue;
        private const float GarbagePowerPerUnit = float.MaxValue;

        private struct OriginalUtilityValues
        {
            public int BaseProduction;
            public int WindProduction;
            public float WindMaximumWind;
            public int SolarProduction;
            public float WaterPowerProductionFactor;
            public float WaterPowerCapacityFactor;
            public int GroundWaterProduction;
            public int GroundWaterMaximum;
            public int GarbagePowerCapacity;
            public float GarbageProductionPerUnit;
            public int WaterPumpCapacity;
            public float WaterPumpPurification;
            public int SewageCapacity;
            public float SewagePurification;
            public int GarbageProcessingSpeed;
            public int GarbageStorageCapacity;
        }

        private struct AppliedMultipliers : IEquatable<AppliedMultipliers>
        {
            public int BasePower;
            public int WindPower;
            public int SolarPower;
            public int HydroPower;
            public int GeothermalPower;
            public int GarbagePower;
            public int WaterPumping;
            public int SewageOutlet;
            public int GarbageProcessing;
            public int GarbageStorage;
            public bool MaxEverything;

            public bool Equals(AppliedMultipliers other)
            {
                return MaxEverything == other.MaxEverything
                    && BasePower == other.BasePower
                    && WindPower == other.WindPower
                    && SolarPower == other.SolarPower
                    && HydroPower == other.HydroPower
                    && GeothermalPower == other.GeothermalPower
                    && GarbagePower == other.GarbagePower
                    && WaterPumping == other.WaterPumping
                    && SewageOutlet == other.SewageOutlet
                    && GarbageProcessing == other.GarbageProcessing
                    && GarbageStorage == other.GarbageStorage;
            }
        }

        private EntityQuery _utilityPrefabQuery;
        private readonly Dictionary<Entity, OriginalUtilityValues> _originalStats = new Dictionary<Entity, OriginalUtilityValues>();
        private AppliedMultipliers _lastApplied;
        private bool _hasAppliedOnce;

        protected override void OnCreate()
        {
            base.OnCreate();

            _utilityPrefabQuery = GetEntityQuery(new EntityQueryDesc
            {
                Any = new[]
                {
                    ComponentType.ReadWrite<PowerPlantData>(),
                    ComponentType.ReadWrite<WindPoweredData>(),
                    ComponentType.ReadWrite<SolarPoweredData>(),
                    ComponentType.ReadWrite<WaterPoweredData>(),
                    ComponentType.ReadWrite<GroundWaterPoweredData>(),
                    ComponentType.ReadWrite<GarbagePoweredData>(),
                    ComponentType.ReadWrite<WaterPumpingStationData>(),
                    ComponentType.ReadWrite<SewageOutletData>(),
                    ComponentType.ReadWrite<GarbageFacilityData>()
                }
            });

            RequireForUpdate(_utilityPrefabQuery);
        }

        protected override void OnUpdate()
        {
            if (Mod.Settings == null)
                return;

            var current = new AppliedMultipliers
            {
                MaxEverything = Mod.Settings.MaxEverything,
                BasePower = Mathf.Clamp(Mod.Settings.BasePowerMultiplier, 1, MaxSliderMultiplier),
                WindPower = Mathf.Clamp(Mod.Settings.WindPowerMultiplier, 1, MaxSliderMultiplier),
                SolarPower = Mathf.Clamp(Mod.Settings.SolarPowerMultiplier, 1, MaxSliderMultiplier),
                HydroPower = Mathf.Clamp(Mod.Settings.HydroPowerMultiplier, 1, MaxSliderMultiplier),
                GeothermalPower = Mathf.Clamp(Mod.Settings.GeothermalPowerMultiplier, 1, MaxSliderMultiplier),
                GarbagePower = Mathf.Clamp(Mod.Settings.GarbagePowerMultiplier, 1, MaxSliderMultiplier),
                WaterPumping = Mathf.Clamp(Mod.Settings.WaterPumpingMultiplier, 1, MaxSliderMultiplier),
                SewageOutlet = Mathf.Clamp(Mod.Settings.SewageOutletMultiplier, 1, MaxSliderMultiplier),
                GarbageProcessing = Mathf.Clamp(Mod.Settings.GarbageProcessingMultiplier, 1, MaxSliderMultiplier),
                GarbageStorage = Mathf.Clamp(Mod.Settings.GarbageStorageMultiplier, 1, MaxSliderMultiplier)
            };

            int currentPrefabCount = _utilityPrefabQuery.CalculateEntityCount();

            if (_hasAppliedOnce && current.Equals(_lastApplied) && currentPrefabCount == _originalStats.Count)
                return;

            using var entities = _utilityPrefabQuery.ToEntityArray(Allocator.Temp);

            foreach (Entity entity in entities)
            {
                if (!_originalStats.TryGetValue(entity, out OriginalUtilityValues orig))
                {
                    orig = CaptureOriginalValues(entity);
                    _originalStats[entity] = orig;
                }

                ApplyMultipliers(entity, orig, current);
            }

            _lastApplied = current;
            _hasAppliedOnce = true;
            Mod.log.Info($"Applied utility output multipliers to {entities.Length} prefabs ({(current.MaxEverything ? "MAX" : "multiplier")} mode).");
        }

        private OriginalUtilityValues CaptureOriginalValues(Entity entity)
        {
            var orig = new OriginalUtilityValues();

            if (EntityManager.HasComponent<PowerPlantData>(entity))
                orig.BaseProduction = EntityManager.GetComponentData<PowerPlantData>(entity).m_ElectricityProduction;

            if (EntityManager.HasComponent<WindPoweredData>(entity))
            {
                var wind = EntityManager.GetComponentData<WindPoweredData>(entity);
                orig.WindProduction = wind.m_Production;
                orig.WindMaximumWind = wind.m_MaximumWind;
            }

            if (EntityManager.HasComponent<SolarPoweredData>(entity))
                orig.SolarProduction = EntityManager.GetComponentData<SolarPoweredData>(entity).m_Production;

            if (EntityManager.HasComponent<WaterPoweredData>(entity))
            {
                var water = EntityManager.GetComponentData<WaterPoweredData>(entity);
                orig.WaterPowerProductionFactor = water.m_ProductionFactor;
                orig.WaterPowerCapacityFactor = water.m_CapacityFactor;
            }

            if (EntityManager.HasComponent<GroundWaterPoweredData>(entity))
            {
                var ground = EntityManager.GetComponentData<GroundWaterPoweredData>(entity);
                orig.GroundWaterProduction = ground.m_Production;
                orig.GroundWaterMaximum = ground.m_MaximumGroundWater;
            }

            if (EntityManager.HasComponent<GarbagePoweredData>(entity))
            {
                var garbagePower = EntityManager.GetComponentData<GarbagePoweredData>(entity);
                orig.GarbagePowerCapacity = garbagePower.m_Capacity;
                orig.GarbageProductionPerUnit = garbagePower.m_ProductionPerUnit;
            }

            if (EntityManager.HasComponent<WaterPumpingStationData>(entity))
            {
                var waterPump = EntityManager.GetComponentData<WaterPumpingStationData>(entity);
                orig.WaterPumpCapacity = waterPump.m_Capacity;
                orig.WaterPumpPurification = waterPump.m_Purification;
            }

            if (EntityManager.HasComponent<SewageOutletData>(entity))
            {
                var sewage = EntityManager.GetComponentData<SewageOutletData>(entity);
                orig.SewageCapacity = sewage.m_Capacity;
                orig.SewagePurification = sewage.m_Purification;
            }

            if (EntityManager.HasComponent<GarbageFacilityData>(entity))
            {
                var garbage = EntityManager.GetComponentData<GarbageFacilityData>(entity);
                orig.GarbageProcessingSpeed = garbage.m_ProcessingSpeed;
                orig.GarbageStorageCapacity = garbage.m_GarbageCapacity;
            }

            return orig;
        }

        private void ApplyMultipliers(Entity entity, OriginalUtilityValues orig, AppliedMultipliers mult)
        {
            bool op = mult.MaxEverything;

            if (EntityManager.HasComponent<PowerPlantData>(entity))
            {
                var data = EntityManager.GetComponentData<PowerPlantData>(entity);
                data.m_ElectricityProduction = op ? MaxOutputValue : ScaleInt(orig.BaseProduction, mult.BasePower);
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<WindPoweredData>(entity))
            {
                var data = EntityManager.GetComponentData<WindPoweredData>(entity);
                data.m_Production = op ? MaxOutputValue : ScaleInt(orig.WindProduction, mult.WindPower);
                // Lower the wind speed that yields full output so turbines run at 100% efficiency.
                data.m_MaximumWind = op ? MaxWindEfficiencyThreshold : orig.WindMaximumWind;
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<SolarPoweredData>(entity))
            {
                var data = EntityManager.GetComponentData<SolarPoweredData>(entity);
                data.m_Production = op ? MaxOutputValue : ScaleInt(orig.SolarProduction, mult.SolarPower);
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<WaterPoweredData>(entity))
            {
                var data = EntityManager.GetComponentData<WaterPoweredData>(entity);
                data.m_ProductionFactor = op ? MaxHydroFactor : orig.WaterPowerProductionFactor * mult.HydroPower;
                data.m_CapacityFactor = op ? MaxHydroFactor : orig.WaterPowerCapacityFactor * mult.HydroPower;
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<GroundWaterPoweredData>(entity))
            {
                var data = EntityManager.GetComponentData<GroundWaterPoweredData>(entity);
                data.m_Production = op ? MaxOutputValue : ScaleInt(orig.GroundWaterProduction, mult.GeothermalPower);
                // Keep production at full even on scarce groundwater.
                data.m_MaximumGroundWater = op ? 1 : orig.GroundWaterMaximum;
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<GarbagePoweredData>(entity))
            {
                var data = EntityManager.GetComponentData<GarbagePoweredData>(entity);
                data.m_ProductionPerUnit = op ? GarbagePowerPerUnit : orig.GarbageProductionPerUnit * mult.GarbagePower;
                data.m_Capacity = op ? MaxOutputValue : orig.GarbagePowerCapacity;
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<WaterPumpingStationData>(entity))
            {
                var data = EntityManager.GetComponentData<WaterPumpingStationData>(entity);
                data.m_Capacity = op ? MaxOutputValue : ScaleInt(orig.WaterPumpCapacity, mult.WaterPumping);
                data.m_Purification = op ? 1f : orig.WaterPumpPurification;
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<SewageOutletData>(entity))
            {
                var data = EntityManager.GetComponentData<SewageOutletData>(entity);
                data.m_Capacity = op ? MaxOutputValue : ScaleInt(orig.SewageCapacity, mult.SewageOutlet);
                data.m_Purification = op ? 1f : orig.SewagePurification;
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<GarbageFacilityData>(entity))
            {
                var data = EntityManager.GetComponentData<GarbageFacilityData>(entity);
                data.m_ProcessingSpeed = op ? MaxOutputValue : ScaleInt(orig.GarbageProcessingSpeed, mult.GarbageProcessing);
                data.m_GarbageCapacity = op ? MaxOutputValue : ScaleInt(orig.GarbageStorageCapacity, mult.GarbageStorage);
                EntityManager.SetComponentData(entity, data);
            }
        }

        private static int ScaleInt(int baseValue, int multiplier)
        {
            return (int)Mathf.Min((long)baseValue * multiplier, int.MaxValue);
        }
    }
}