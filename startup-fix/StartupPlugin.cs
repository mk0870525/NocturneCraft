using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace Nocturne.Startup
{
    [BepInPlugin("nocturnecraft.startup.cacheisolation", "NocturneCraft Startup Cache Isolation", "2.0.1")]
    [BepInDependency("dev.mythic.vrising.serverlaunchfix", "0.2.0")]
    public sealed class StartupPlugin : BasePlugin
    {
        private static ManualLogSource logger;
        private Harmony harmony;

        public override void Load()
        {
            if (!string.Equals(Process.GetCurrentProcess().ProcessName, "VRising", StringComparison.OrdinalIgnoreCase))
                return;
            logger = Log;
            harmony = new Harmony("nocturnecraft.startup.cacheisolation");
            var assembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == "ServerLaunchFix");
            if (assembly == null)
            {
                Log.LogError("ServerLaunchFix assembly unavailable; cache isolation not active.");
                return;
            }

            int patched = 0;
            foreach (string typeName in new[] { "ServerLaunchFix.DirectoryLink", "ServerLaunchFix.JunctionPoint" })
            {
                var method = assembly.GetType(typeName, false)?.GetMethod("Create",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                    null, new[] { typeof(string), typeof(string), typeof(bool) }, null);
                if (method == null || method.ReturnType != typeof(void))
                    continue;
                try
                {
                    harmony.Patch(method, prefix: new HarmonyMethod(typeof(StartupPlugin), nameof(BeforeLink)));
                    patched++;
                }
                catch (Exception e) { Log.LogError("Cache link hook failed: " + e); }
            }
            if (patched == 0)
                Log.LogError("Unsupported ServerLaunchFix link API; no cache isolation hook installed.");
            else
                Log.LogInfo("Server unity-libs isolation armed (" + patched + " link APIs).");
        }

        private static bool BeforeLink(string __0, string __1)
        {
            string root = Paths.BepInExRootPath;
            if (!CacheIsolation.IsUnityLibsLink(root, __0, __1))
                return true;
            try
            {
                CacheIsolation.EnsurePrivateDirectory(root, __0, () =>
                    Process.GetProcessesByName("VRisingServer").Length != 0);
                logger.LogInfo("Server unity-libs is a private directory; client DLLs will not be replaced by server regeneration.");
                return false;
            }
            catch (Exception e)
            {
                logger.LogError("Cannot safely isolate server unity-libs: " + e);
                // Do not recreate the known-dangerous shared link after a failed repair.
                throw;
            }
        }

        public override bool Unload()
        {
            harmony?.UnpatchSelf();
            return true;
        }
    }
}
