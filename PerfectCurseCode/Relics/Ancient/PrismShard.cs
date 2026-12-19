using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using PerfectCurse.Cards.Curses;
using PerfectCurse.Powers;

namespace PerfectCurse.Relics.Ancient;

[Pool(typeof(EventRelicPool))]
public sealed class PrismShard : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("DamageBonusPercent", 50m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromCardWithCardHoverTips<Dissociation>()
            .Concat([HoverTipFactory.FromPower<PrismFocusPower>()]);

    public override async Task AfterObtained()
    {
        Flash();
        await CardPileCmd.AddCurseToDeck<Dissociation>(Owner);
    }

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || player.PlayerCombatState?.TurnNumber != 1) return;

        var isElite = Owner.RunState.CurrentRoom?.RoomType == RoomType.Elite
            || Owner.Creature.CombatState?.Encounter?.RoomType == RoomType.Elite;
        if (!isElite) return;

        Flash();
        await PowerCmd.Apply<PrismFocusPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, null);
    }
}
