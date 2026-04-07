using BaseLib.Abstracts;
using BuddyRelics.BuddyRelicsCode.Relics;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace BuddyRelics.BuddyRelicsCode;

[ModInitializer(nameof(Initialize))]
public static class MainFile
{
    public const string ModId = "BuddyRelics"; //Used for resource filepath

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    private static readonly List<Action> _models = new List<Action>
    {
        () => ModHelper.AddModelToPool<SharedRelicPool, Bungus>(),
        () => ModHelper.AddModelToPool<SharedRelicPool, Giftbag>()
    };

    private static void RegisterModels()
    {
        foreach (Action register in _models)
        {
            register();
        }
    }
    
    public static void Initialize()
    {
        
        Harmony harmony = new(ModId);
        harmony.PatchAll();
        RegisterModels();
       // ModHelper.AddModelToPool<SharedRelicPool, Bungus>();
       // ModHelper.AddModelToPool<SharedRelicPool, Giftbag>();
    }
    
}