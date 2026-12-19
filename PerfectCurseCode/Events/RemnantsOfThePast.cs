using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rewards;
using PerfectCurse.Cards.Curses;
using PerfectCurse.Encounters;
using PerfectCurse.Extensions;
using PerfectCurse.Potions;

namespace PerfectCurse.Events;

public sealed class RemnantsOfThePast : PerfectCurseEvent
{
    public override ActModel[] Acts => [ModelDb.Act<Glory>()];
    public override bool IsShared => true;
    public override string? CustomInitialPortraitPath => "pestilence.png".CardPortrait(big: true);
    public override EncounterModel CanonicalEncounter => ModelDb.Encounter<RemnantsSlimeEncounter>();

    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(100)];

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        var owner = RequiredOwner;
        var goldCost = DynamicVars.Gold.IntValue;
        var investigateOption = owner.Gold >= goldCost
            ? Option(InvestigateSource)
            : LockedOption("INVESTIGATE_SOURCE_LOCKED");

        return
        [
            Option(IgnoreThem),
            Option(PutThemOutOfMisery),
            investigateOption
        ];
    }

    private async Task IgnoreThem()
    {
        var owner = RequiredOwner;
        await CardPileCmd.AddCurseToDeck<Plague>(owner);

        var relic = owner.RelicGrabBag.PullFromFront(RelicRarity.Common, owner.RunState);
        if (relic is not null)
            await RelicCmd.Obtain(relic.ToMutable(), owner);

        SetEventFinished(PageDescription("IGNORE"));
    }

    private Task PutThemOutOfMisery()
    {
        var owner = RequiredOwner;
        List<Reward> rewards =
        [
            new RelicReward(owner),
            new RelicReward(owner),
            new PotionReward(owner),
            new PotionReward(owner)
        ];

        EnterCombatWithoutExitingEvent(CanonicalEncounter, rewards, shouldResumeAfterCombat: false);
        return Task.CompletedTask;
    }

    private async Task InvestigateSource()
    {
        var owner = RequiredOwner;
        await PlayerCmd.LoseGold(DynamicVars.Gold.BaseValue, owner);
        await CardPileCmd.AddCurseToDeck<Pestilence>(owner);
        await PotionCmd.TryToProcure(ModelDb.Potion<DeathOfTheSpire>().ToMutable(), owner);
        SetEventFinished(PageDescription("INVESTIGATE"));
    }
}
