using BaseLib.Extensions;
using BaseLib.Utils;
using GodotPlugins.Game;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace BuddyRelics.BuddyRelicsCode.Relics;

[Pool(typeof(SharedRelicPool))]
public class Ukulele : BuddyRelic
{
    
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props,
        Creature target, CardModel? cardSource)
    {
        if (dealer == null)
        {
            return;
        }
        if (!dealer.IsPlayer)
        {
            return;
        }

        if (props.IsPoweredAttack_() && dealer == base.Owner.Creature && base.Owner.RunState.Rng.Niche.NextInt() % 100 <= 25)
        {
            await ApplyDamage(Math.Floor(result.TotalDamage*0.3m), target, choiceContext);
        }
    }

    private async Task<IEnumerable<Creature>> ApplyDamage(decimal value, Creature? target, PlayerChoiceContext choiceContext)
    {
        if (base.Owner.Creature.CombatState == null)
        {
            throw new ArgumentNullException(nameof(base.Owner.Creature.CombatState));
        }
        
        List<Creature> list = base.Owner.Creature.CombatState.GetTeammatesOf(target).Where(c => c.IsHittable).ToList();
        if (list.Count == 0)
        {
            return Array.Empty<Creature>();
        }

        foreach (Creature item in list)
        {
            VfxCmd.PlayOnCreature(item,"vfx/vfx_attack_lightning");
            SfxCmd.Play("event:/sfx/characters/defect/defect_lightning_passive");
        }
        await CreatureCmd.Damage(choiceContext, list, value, ValueProp.Unpowered, base.Owner.Creature);
        return list;
    }
}