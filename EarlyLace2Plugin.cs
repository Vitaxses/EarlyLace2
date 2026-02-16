using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

namespace EarlyLace2;

[BepInDependency(Silksong.FsmUtil.Plugin.Id)]
[BepInAutoPlugin(id: "io.github.vitaxses.earlylace2")]
public partial class EarlyLace2Plugin : BaseUnityPlugin
{
    public static ConfigEntry<ModeType> Mode = null!;

    private Harmony harmony = new(Id);

    private void Awake()
    {
        harmony.PatchAll();
        Mode = Config.Bind("General", "Mode", ModeType.TwoMelodies);
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }
}

public enum ModeType
{
    NoMelodies,
    OneMelody,
    TwoMelodies,
    ThreeMelodies,
    FaydownCloak
}
