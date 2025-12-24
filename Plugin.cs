using BepInEx;
using HarmonyLib;
using UnityEngine;
using ZeepSDK.Scripting;

namespace SOAP
{
    [BepInPlugin(pluginGUID, pluginName, pluginVersion)]
    [BepInDependency("ZeepSDK", BepInDependency.DependencyFlags.HardDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string pluginGUID = "com.metalted.zeepkist.soap";
        public const string pluginName = "SOAP";
        public const string pluginVersion = "1.0";
        public static Plugin Instance;
        public SOAPService Soap { get; private set; }
        public SOAPImuiRunner Runner { get; private set; }

        private void Awake()
        {
            Harmony harmony = new Harmony(pluginGUID);
            harmony.PatchAll();

            Instance = this;

            Soap = new SOAPService();
            Soap.Initialize(new SOAPWindowManager(), new SOAPEventBus());

            Runner = gameObject.AddComponent<SOAPImuiRunner>();

            ScriptingApi.RegisterType<Vector2>();
            ScriptingApi.RegisterType<Vector3>();
            ScriptingApi.RegisterType<Vector4>();
            ScriptingApi.RegisterType<Color>();
            ScriptingApi.RegisterEvent<SOAPOnEvent>();
            ScriptingApi.RegisterFunction<SOAPLoadWindowFunction>();
            ScriptingApi.RegisterFunction<SOAPOpenWindowFunction>();
            ScriptingApi.RegisterFunction<SOAPCloseWindowFunction>();
            ScriptingApi.RegisterFunction<SOAPToggleWindowFunction>();
            ScriptingApi.RegisterFunction<SOAPRemoveWindowFunction>();

            // Plugin startup logic
            Logger.LogInfo($"System for On-the-fly Application Panels Activated!");
        }
    }

    [HarmonyPatch(typeof(MainMenuUI), "Awake")]
    public class MainMenuUIAwake
    {
        public static void Postfix()
        {
            Plugin.Instance.Runner.Initialize();
        }
    }
}
