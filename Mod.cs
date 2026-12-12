using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;
using Game.Settings;
using HarmonyLib;
using System.Reflection;
using Colossal.IO.AssetDatabase;

namespace CitiesSkyline2R
{
    public class Mod : IMod
    {
        // AppData\LocalLow\Colossal Order\Cities Skylines II\Logs\CitiesSkyline2R.log
        public static ILog log = LogManager.GetLogger($"{nameof(CitiesSkyline2R)}.{nameof(Mod)}")
            .SetShowsErrorsInUI(false);

        public static Setting? Settings { get; private set; }

        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info("CitiesSkyline2R loading...");

            Settings = new Setting(this);
            Settings.RegisterInOptionsUI();
            GameManager.instance.localizationManager.AddSource("en-US", new LocaleEN(Settings));
            AssetDatabase.global.LoadSettings(nameof(CitiesSkyline2R), Settings, new Setting(this));

            updateSystem.UpdateAt<PowerBoostSystem>(SystemUpdatePhase.MainLoop);
            updateSystem.UpdateAt<ServiceBoostSystem>(SystemUpdatePhase.MainLoop);
            updateSystem.UpdateAt<AchievementFixerSystem>(SystemUpdatePhase.MainLoop);
        }

        public void OnDispose()
        {
            log.Info("Disposing CitiesSkyline2R");
            if (Settings != null)
            {
                Settings.UnregisterInOptionsUI();
                Settings = null;
            }
        }
    }
}
