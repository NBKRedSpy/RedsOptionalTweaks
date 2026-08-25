using HarmonyLib;
using MGSC;
using RedsOptionalTweaks.Mcm;
using RedsOptionalTweaks.Utils;
using RedsOptionalTweaks_Bootstrap;
using System;
using System.Collections.Generic;
using sd = System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;
using Logger = RedsOptionalTweaks.Utils.Logger;
using System.Threading;
using System.Data.SqlClient;

namespace RedsOptionalTweaks
{
    public class LogFilter : ILogHandler
    {
        private System.Timers.Timer SummaryTimer { get; set; }
        private long DiscardedBytes = 0;

        private ILogHandler defaultLogHandler = Debug.unityLogger.logHandler;

        public LogFilter()
        {
            SummaryTimer = new System.Timers.Timer()
            { 
                Interval = 60_000,
                AutoReset = false,
            };

            SummaryTimer.Elapsed += SummaryTimer_Elapsed;
            SummaryTimer.Enabled = true;
            SummaryTimer.Start();
        }

        private void SummaryTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if(DiscardedBytes > 0)
            {
                defaultLogHandler.LogFormat(LogType.Log, null, $"Log Filter Discarded {DiscardedBytes:N0} bytes of log output in the last minute.");
                DiscardedBytes = 0;
            }

            SummaryTimer.Start();

        }

        public void LogException(Exception exception, UnityEngine.Object context)
        {
            Debug.LogException(exception, context);
        }

        public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
        {

            //sd.StackTrace stackTrace = new sd.StackTrace();

            if (format.StartsWith("[UnlimitedCargoStacks")) {
                //Valuetype, so threading doesn't matter.
                DiscardedBytes += format.Length;
                return;
            }

            //defaultLogHandler.LogFormat(LogType.Log, null, "Intercepted", Array.Empty<object>());
            defaultLogHandler.LogFormat(LogType.Log, null, Environment.StackTrace, Array.Empty<object>());
            defaultLogHandler.LogFormat(logType, context, format, args);
        }
    }
    public class Plugin : BootstrapMod
    {
        public const string ReloadCommandKey = "ReloadWeapon";


        public static ConfigDirectories ConfigDirectories = new ConfigDirectories();

        public static ModConfig Config { get; private set; }

        public static Logger Logger = new Logger();

        public Plugin(HookEvents hookEvents, bool isBeta) : base(hookEvents, isBeta)
        {
            hookEvents.AfterConfigsLoaded += AfterConfig;
        }

        public static FeatureDisableManager DisableManager { get; private set; }

        public static State State { get; set; } = null;

        internal static McmConfiguration McmConfiguration { get; private set; }

        public static void AfterConfig(IModContext context)
        {

            State = context.State;  

            Directory.CreateDirectory(ConfigDirectories.ModPersistenceFolder);
            Config =  new ModConfig(ConfigDirectories.ConfigPath).LoadConfig();

            // Load feature force-disable flags
            string disablePath = Path.Combine(
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
                "FeatureDisable.json"
            );
            DisableManager = new FeatureDisableManager(disablePath);
            DisableManager.LoadDisableFlags();

            McmConfiguration = new McmConfiguration(Config);
            McmConfiguration.TryConfigure();

            ApplyNonHarmonyPatches();

            new Harmony("NBKRedSpy_" + ConfigDirectories.ModAssemblyName).PatchAll();

            Debug.unityLogger.logHandler = new LogFilter();
            Debug.unityLogger.logEnabled = true;
            Debug.unityLogger.filterLogType = LogType.Log;
            

        }

        private static void ApplyNonHarmonyPatches()
        {
            //Increases the ship speed if enabled.
            if (DisableManager.IsFeatureEnabled(
                nameof(ModConfig.EnableShipSpeedBoost),
                Config.EnableShipSpeedBoost))
            {
                Data.Global.DistanceToHours /= Config.ShipSpeedIncrease;
            }
        }

        private static bool IsCompatibleWithGameVersion()
        {

            bool isCompatible = GetNumericVersion(Application.version) >= new Version(0, 9, 6);

            if(!isCompatible)
            {
                Logger.LogError($"Misc Tweaks mod is not compatible with game version {Application.version}.  Disabling mod.");
            }

            return isCompatible;
        }

        private static Version GetNumericVersion(string versionString)
        {
            // Only take the numeric parts as build and store version are store specific.

            List<string> numericParts =
                versionString.Split('.')
                .TakeWhile(x => Regex.IsMatch(x, @"^\d+$"))
                .ToList();

            // Pad with zeros if less than 2 parts (Version requires at least major, minor)
            while (numericParts.Count < 2) numericParts.Add("0");

            string numericVersion = string.Join(".", numericParts.Take(4).ToArray()); // Version supports up to 4 parts

            return new Version(numericVersion);
        }


    }
}
