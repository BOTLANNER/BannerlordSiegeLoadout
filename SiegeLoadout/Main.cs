using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;

using Bannerlord.UIExtenderEx;

using HarmonyLib;

using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

using Debug = TaleWorlds.Library.Debug;

namespace SiegeLoadout
{
    public class Main : MBSubModuleBase
    {
        public static readonly string Name = typeof(Main).Namespace;
        public static readonly string DisplayName = "Siege Loadout"; // to be shown to humans in-game
        public static readonly string HarmonyDomain = "com.b0tlanner.bannerlord." + Name.ToLower();

        internal static readonly Color ImportantTextColor = Color.FromUint(0x00F16D26); // orange

        internal static Settings? Settings;

        private static readonly IOptionalPatch[] HarmonyOptionalPatches;

        private bool _loaded;
        public static Harmony? Harmony;
        private UIExtender? _extender;

        static Main()
        {
            try
            {
                HarmonyOptionalPatches = new IOptionalPatch[]
                {
                };
            }
            catch (System.Exception e)
            {
                TaleWorlds.Library.Debug.PrintError(e.Message, e.StackTrace);
                Debug.WriteDebugLineOnScreen(e.ToString());
                Debug.SetCrashReportCustomString(e.Message);
                Debug.SetCrashReportCustomStack(e.StackTrace);

                HarmonyOptionalPatches = new IOptionalPatch[0];
            }

        }

        protected override void OnSubModuleLoad()
        {
            try
             {
                base.OnSubModuleLoad();
                Harmony = new Harmony(HarmonyDomain);

                foreach (var patch in HarmonyOptionalPatches)
                {
                    patch.OnSubModuleLoad(Harmony);
                }
                foreach (var type in typeof(Main).Assembly.GetTypes())
                {
                    if (type.GetCustomAttributes(typeof(HarmonyPatch), false).Length == 0)
                    {
                        continue;
                    }
                    try
                    {
                        Harmony.CreateClassProcessor(type).Patch();
                    }
                    catch (System.Exception e)
                    {
                        TaleWorlds.Library.Debug.PrintError($"Siege Loadout: failed to apply patches in {type.FullName}: {e.Message}", e.StackTrace);
                    }
                }

                _extender = UIExtender.Create(HarmonyDomain);
                _extender.Register(typeof(Main).Assembly);
                _extender.Enable();

                InventoryEquipmentPatches.PatchLate();
            }
            catch (System.Exception e)
            {
                if (Debugger.IsAttached)
                {
                    Debugger.Break();
                }
                TaleWorlds.Library.Debug.PrintError(e.Message, e.StackTrace);
                Debug.WriteDebugLineOnScreen(e.ToString());
                Debug.SetCrashReportCustomString(e.Message);
                Debug.SetCrashReportCustomStack(e.StackTrace);
            }
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            try
            {

                if (Settings.Instance is not null && Settings.Instance != Settings)
                {
                    Settings = Settings.Instance;

                    // register for settings property-changed events
                    Settings.PropertyChanged += Settings_OnPropertyChanged;
                }

                if (!_loaded)
                {
                    InformationManager.DisplayMessage(new InformationMessage($"Loaded {DisplayName}", ImportantTextColor));
                    _loaded = true;


                    foreach (var patch in HarmonyOptionalPatches)
                    {
                        patch.OnBeforeInitialModuleScreenSetAsRoot(Harmony ??= new Harmony(HarmonyDomain));
                    }
                }
            }
            catch (System.Exception e)
            {
                TaleWorlds.Library.Debug.PrintError(e.Message, e.StackTrace);
                Debug.WriteDebugLineOnScreen(e.ToString());
                Debug.SetCrashReportCustomString(e.Message);
                Debug.SetCrashReportCustomStack(e.StackTrace);
            }
        }

        protected override void OnGameStart(Game game, IGameStarter starterObject)
        {
            try
            {
                base.OnGameStart(game, starterObject);

                if (game.GameType is Campaign)
                {
                    var initializer = (CampaignGameStarter) starterObject;
                    AddBehaviors(initializer);
                }
            }
            catch (System.Exception e) { TaleWorlds.Library.Debug.PrintError(e.Message, e.StackTrace); Debug.WriteDebugLineOnScreen(e.ToString()); Debug.SetCrashReportCustomString(e.Message); Debug.SetCrashReportCustomStack(e.StackTrace); }
        }

        private void AddBehaviors(CampaignGameStarter gameInitializer)
        {
            try
            {
                gameInitializer.AddBehavior(new SiegeLoadoutBehavior());
            }
            catch (System.Exception e) { TaleWorlds.Library.Debug.PrintError(e.Message, e.StackTrace); Debug.WriteDebugLineOnScreen(e.ToString()); Debug.SetCrashReportCustomString(e.Message); Debug.SetCrashReportCustomStack(e.StackTrace); }
        }

        protected static void Settings_OnPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            try
            {
                if (sender is Settings settings && args.PropertyName == Settings.SaveTriggered)
                {
                }
            }
            catch (System.Exception e) { TaleWorlds.Library.Debug.PrintError(e.Message, e.StackTrace); Debug.WriteDebugLineOnScreen(e.ToString()); Debug.SetCrashReportCustomString(e.Message); Debug.SetCrashReportCustomStack(e.StackTrace); }
        }
    }
}
