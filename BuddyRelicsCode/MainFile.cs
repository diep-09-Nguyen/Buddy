using BuddyRelics.BuddyRelicsCode.Relics;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace BuddyRelics.BuddyRelicsCode;

[ModInitializer(nameof(Initialize))]
public static class MainFile
{
    public const string ModId = "BuddyRelics"; //Used for resource filepath

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    private static readonly List<Action> Models = [
        ModHelper.AddModelToPool<SharedRelicPool, Bungus>,
        ModHelper.AddModelToPool<SharedRelicPool, Giftbag>,
        ModHelper.AddModelToPool<SharedRelicPool, Ukulele>,
    ];

    private static void RegisterModels()
    {
        foreach (Action register in Models)
        {
            register();
        }
    }
    
    public static void Initialize()
    {
        Logger.Info("Buddy Relics installed.");
        //Harmony harmony = new(ModId);
        //harmony.PatchAll();
        RegisterModels();
    }
    
}