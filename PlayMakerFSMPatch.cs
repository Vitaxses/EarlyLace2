using HarmonyLib;
using HutongGames.PlayMaker;
using Silksong.FsmUtil;

namespace EarlyLace2;

[HarmonyPatch(typeof(PlayMakerFSM), nameof(PlayMakerFSM.Start))]
internal static class PlayMakerFSMPatch
{
    private static int GetUnlockedMelodies()
    {
        int result = 0;
        var pd = PlayerData.instance;
        if (pd != null)
        {
            if (pd.HasMelodyArchitect) result++;
            if (pd.HasMelodyConductor) result++;
            if (pd.HasMelodyLibrarian) result++;
        }
        return result;
    }

    private const string UnlockEvent = "UNLOCK READY";
    private const string CancelEvent = "CANCEL";

    [HarmonyPostfix]
    private static void Postfix_Start(PlayMakerFSM __instance)
    {
        if (__instance is not { FsmName: "Sequence", name: "Boss Scene", gameObject.scene.name: "Cog_Dancers" })
            return;

        var mode = EarlyLace2Plugin.Mode.Value;

        if (mode == ModeType.ThreeMelodies || GetUnlockedMelodies() > 2)
            return;

        FsmState npcTalksEnd = __instance.GetState("NPC Talks End")!;
        npcTalksEnd.DisableActions(5, 6);
        npcTalksEnd.AddMethod((action) =>
        {
            int melodies = GetUnlockedMelodies();
            var pd = PlayerData.instance;
            switch (mode)
            {
                case ModeType.FaydownCloak:
                __instance.SendEvent(pd.hasDoubleJump ? UnlockEvent : CancelEvent);
                break;
                
                case ModeType.NoMelodies:
                __instance.SendEvent(UnlockEvent);
                break;

                case ModeType.OneMelody:
                __instance.SendEvent(melodies > 0 ? UnlockEvent : CancelEvent);
                break;

                case ModeType.TwoMelodies:
                __instance.SendEvent(melodies > 1 ? UnlockEvent : CancelEvent);
                break;
            }
        });
    }
}
