using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using PerfectCurse.Encounters;
using PerfectCurse.Extensions;
using PerfectCurse.Relics.Standard;

namespace PerfectCurse.Events;

public sealed class ColosseumArena : PerfectCurseEvent
{
    public override bool IsShared => true;
    public override string? CustomInitialPortraitPath => "brutality.png".CardPortrait(big: true);
    public override EncounterModel CanonicalEncounter => ModelDb.Encounter<ColosseumArenaEncounter>();

    // 仅允许通过“竞技场对决卷”遗物触发，不进入常规问号事件池
    public override bool IsAllowed(IRunState runState) => false;

    protected override IReadOnlyList<EventOption> GenerateInitialOptions() =>
    [
        Option(EnterArenaCombat)
    ];

    private Task EnterArenaCombat()
    {
        var owner = RequiredOwner;
        foreach (var scroll in owner.Relics.OfType<ArenaDuelScroll>().Where(relic => !relic.IsConsumed))
            scroll.MarkConsumed();

        List<Reward> bossRewards =
        [
            new GoldReward(100, owner),
            new RelicReward(owner),
            new CardReward(CardCreationOptions.ForRoom(owner, RoomType.Boss), 3, owner)
        ];

        EnterCombatWithoutExitingEvent(CanonicalEncounter, bossRewards, shouldResumeAfterCombat: true);
        return Task.CompletedTask;
    }

    public override Task Resume(AbstractRoom exitedRoom)
    {
        var owner = RequiredOwner;
        var ownedIds = owner.Relics.Select(relic => relic.Id).ToHashSet();
        var ancientPool = ModelDb.AllRelics
            .Where(relic => relic.Rarity == RelicRarity.Ancient
                && !relic.Id.Entry.Contains("NEOW", StringComparison.OrdinalIgnoreCase)
                && !ownedIds.Contains(relic.Id))
            .ToList();

        var choices = new List<RelicModel>();
        for (var i = 0; i < 3 && ancientPool.Count > 0; i++)
        {
            var picked = Rng.NextItem(ancientPool);
            if (picked is null) break;
            ancientPool.Remove(picked);
            choices.Add(picked);
        }

        if (choices.Count == 0)
        {
            SetEventFinished(PageDescription("DONE"));
            return Task.CompletedTask;
        }

        var options = choices.Select(relic => Option(
            async () =>
            {
                await RelicCmd.Obtain(relic.ToMutable(), owner);
                SetEventFinished(PageDescription("DONE"));
            },
            relic.Title,
            relic.DynamicDescription,
            relic.HoverTip)).ToList();

        SetEventState(PageDescription("VICTORY"), options);
        return Task.CompletedTask;
    }
}
