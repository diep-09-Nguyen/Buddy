using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace BuddyRelics.BuddyRelicsCode.Relics;

[Pool(typeof(SharedRelicPool))]
public class Bungus() : BuddyRelic
{
    
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(2m)];
    
    public override async Task BeforeTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        if (side == base.Owner.Creature.Side && base.Status == RelicStatus.Active)
        {
            IEnumerable<Creature> enumerable = from c in base.Owner.Creature.CombatState.GetTeammatesOf(base.Owner.Creature)
                where c != null && c.IsAlive && c.IsPlayer
                select c;
            foreach (Creature item in enumerable)
            {
                await CreatureCmd.Heal(item, base.DynamicVars.Heal.BaseValue);
            }
            base.Status = RelicStatus.Normal;
            Flash();
        }
    }
    
    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != base.Owner)
        {
            return Task.CompletedTask;
        }
        base.Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    
    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, CombatState combatState)
    {
        if (side != base.Owner.Creature.Side)
        {
            return Task.CompletedTask;
        }

        base.Status = RelicStatus.Active;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        base.Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }
}