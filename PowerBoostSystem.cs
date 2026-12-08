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
        private struct OriginalUtilityValues
        {
            public int BaseProduction;
            public int WindProduction;
            public int SolarProduction;
            public float WaterPowerProductionFactor;
            public float WaterPowerCapacityFactor;
            public int GroundWaterProduction;
            public float GarbageProductionPerUnit;
            public int WaterPumpCapacity;
            public int SewageCapacity;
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

            public bool Equals(AppliedMultipliers other)
            {
                return BasePower == other.BasePower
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
                BasePower = Mathf.Clamp(Mod.Settings.BasePowerMultiplier, 1, 100),
                WindPower = Mathf.Clamp(Mod.Settings.WindPowerMultiplier, 1, 100),
                SolarPower = Mathf.Clamp(Mod.Settings.SolarPowerMultiplier, 1, 100),
                HydroPower = Mathf.Clamp(Mod.Settings.HydroPowerMultiplier, 1, 100),
                GeothermalPower = Mathf.Clamp(Mod.Settings.GeothermalPowerMultiplier, 1, 100),
                GarbagePower = Mathf.Clamp(Mod.Settings.GarbagePowerMultiplier, 1, 100),
                WaterPumping = Mathf.Clamp(Mod.Settings.WaterPumpingMultiplier, 1, 100),
                SewageOutlet = Mathf.Clamp(Mod.Settings.SewageOutletMultiplier, 1, 100),
                GarbageProcessing = Mathf.Clamp(Mod.Settings.GarbageProcessingMultiplier, 1, 100),
                GarbageStorage = Mathf.Clamp(Mod.Settings.GarbageStorageMultiplier, 1, 100)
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
            Mod.log.Info($"Applied utility output multipliers to {entities.Length} prefabs.");
        }

        private OriginalUtilityValues CaptureOriginalValues(Entity entity)
        {
            var orig = new OriginalUtilityValues();

            if (EntityManager.HasComponent<PowerPlantData>(entity))
                orig.BaseProduction = EntityManager.GetComponentData<PowerPlantData>(entity).m_ElectricityProduction;

            if (EntityManager.HasComponent<WindPoweredData>(entity))
                orig.WindProduction = EntityManager.GetComponentData<WindPoweredData>(entity).m_Production;

            if (EntityManager.HasComponent<SolarPoweredData>(entity))
                orig.SolarProduction = EntityManager.GetComponentData<SolarPoweredData>(entity).m_Production;

            if (EntityManager.HasComponent<WaterPoweredData>(entity))
            {
                var water = EntityManager.GetComponentData<WaterPoweredData>(entity);
                orig.WaterPowerProductionFactor = water.m_ProductionFactor;
                orig.WaterPowerCapacityFactor = water.m_CapacityFactor;
            }

            if (EntityManager.HasComponent<GroundWaterPoweredData>(entity))
                orig.GroundWaterProduction = EntityManager.GetComponentData<GroundWaterPoweredData>(entity).m_Production;

            if (EntityManager.HasComponent<GarbagePoweredData>(entity))
                orig.GarbageProductionPerUnit = EntityManager.GetComponentData<GarbagePoweredData>(entity).m_ProductionPerUnit;

            if (EntityManager.HasComponent<WaterPumpingStationData>(entity))
                orig.WaterPumpCapacity = EntityManager.GetComponentData<WaterPumpingStationData>(entity).m_Capacity;

            if (EntityManager.HasComponent<SewageOutletData>(entity))
                orig.SewageCapacity = EntityManager.GetComponentData<SewageOutletData>(entity).m_Capacity;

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
            if (EntityManager.HasComponent<PowerPlantData>(entity))
            {
                var data = EntityManager.GetComponentData<PowerPlantData>(entity);
                data.m_ElectricityProduction = ScaleInt(orig.BaseProduction, mult.BasePower);
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<WindPoweredData>(entity))
            {
                var data = EntityManager.GetComponentData<WindPoweredData>(entity);
                data.m_Production = ScaleInt(orig.WindProduction, mult.WindPower);
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<SolarPoweredData>(entity))
            {
                var data = EntityManager.GetComponentData<SolarPoweredData>(entity);
                data.m_Production = ScaleInt(orig.SolarProduction, mult.SolarPower);
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<WaterPoweredData>(entity))
            {
                var data = EntityManager.GetComponentData<WaterPoweredData>(entity);
                data.m_ProductionFactor = orig.WaterPowerProductionFactor * mult.HydroPower;
                data.m_CapacityFactor = orig.WaterPowerCapacityFactor * mult.HydroPower;
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<GroundWaterPoweredData>(entity))
            {
                var data = EntityManager.GetComponentData<GroundWaterPoweredData>(entity);
                data.m_Production = ScaleInt(orig.GroundWaterProduction, mult.GeothermalPower);
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<GarbagePoweredData>(entity))
            {
                var data = EntityManager.GetComponentData<GarbagePoweredData>(entity);
                data.m_ProductionPerUnit = orig.GarbageProductionPerUnit * mult.GarbagePower;
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<WaterPumpingStationData>(entity))
            {
                var data = EntityManager.GetComponentData<WaterPumpingStationData>(entity);
                data.m_Capacity = ScaleInt(orig.WaterPumpCapacity, mult.WaterPumping);
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<SewageOutletData>(entity))
            {
                var data = EntityManager.GetComponentData<SewageOutletData>(entity);
                data.m_Capacity = ScaleInt(orig.SewageCapacity, mult.SewageOutlet);
                EntityManager.SetComponentData(entity, data);
            }

            if (EntityManager.HasComponent<GarbageFacilityData>(entity))
            {
                var data = EntityManager.GetComponentData<GarbageFacilityData>(entity);
                data.m_ProcessingSpeed = ScaleInt(orig.GarbageProcessingSpeed, mult.GarbageProcessing);
                data.m_GarbageCapacity = ScaleInt(orig.GarbageStorageCapacity, mult.GarbageStorage);
                EntityManager.SetComponentData(entity, data);
            }
        }

        private static int ScaleInt(int baseValue, int multiplier)
        {
            return (int)Mathf.Min((long)baseValue * multiplier, int.MaxValue);
        }
    }
}