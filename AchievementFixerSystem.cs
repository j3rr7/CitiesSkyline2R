using Game;
using System;
using System.Collections.Generic;
using System.Text;
using Colossal.PSI.Common;              // PlatformManager
using Colossal.Serialization.Entities;  // Purpose enum

namespace CitiesSkyline2R
{
    public sealed partial class AchievementFixerSystem : GameSystemBase
    {
        private const int kAssertFrames = 1800; // ~30s @ 60FPS or ~60s @ 30FPS
        private int m_FramesLeft;
        private bool m_LoggedNullWarning;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_FramesLeft = 0;
            Enabled = false;
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);

            if (mode != GameMode.Game)
            {
                Enabled = false;
                return;
            }

            m_FramesLeft = kAssertFrames;
            m_LoggedNullWarning = false;
            Enabled = true;

            ForceEnableIfNeeded("OnGameLoadingComplete");
        }

        protected override void OnUpdate()
        {
            if (m_FramesLeft <= 0)
            {
                Enabled = false;
                return;
            }

            ForceEnableIfNeeded("OnUpdate");
            m_FramesLeft--;
        }

        private void ForceEnableIfNeeded(string source)
        {
            PlatformManager pm = PlatformManager.instance;
            if (pm == null)
            {
                if (!m_LoggedNullWarning)
                {
                    Mod.log.Warn($"{source}: PlatformManager.instance null; skipping.");
                    m_LoggedNullWarning = true;
                }
                return;
            }

            if (!pm.achievementsEnabled)
            {
                Mod.log.Info($"{source}: achievementsEnabled == FALSE; force TRUE.");
                pm.achievementsEnabled = true;
                Mod.log.Info($"{source}: achievementsEnabled = TRUE.");
            }
        }
    }
}
