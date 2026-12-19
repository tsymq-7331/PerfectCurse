using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rewards;
using PerfectCurse.Cards.Curses;
using PerfectCurse.Encounters;
using PerfectCurse.Extensions;

namespace PerfectCurse.Events;

public sealed class FramedForTheft : PerfectCurseEvent
{
    public override ActModel[] Acts => [ModelDb.Act<Underdocks>()];
    public override bool IsShared => true;
    public override bool ShouldReceiveCombatHooks => true;
    public override string? CustomInitialPortraitPath => "theft.png".CardPortrait(big: true);
    public override EncounterModel CanonicalEncounter => ModelDb.Encounter<FramedCultistsEncounter>();

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GoldVar(100),
        new DynamicVar("BailGold", 50m),
        new DynamicVar("RitualStacks", 5m)
    ];

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        var bailGold = DynamicVars["BailGold"].IntValue;
        var explainOption = RequiredOwner.Gold >= bailGold
            ? Option(TryExplain)
            : LockedOption("TRY_EXPLAIN_LOCKED");

        return
        [
            Option(FleeDroppingAll),
            Option(KeepLootAndFight),
            Option(FleeWithLoot),
            explainOption
        ];
    }

    public override async Task BeforeCombatStartLate()
    {
        if (Owner is not { Creature.CombatState: { } combatState } owner) return;

        var choiceContext = new HookPlayerChoiceContext(this, owner, owner.NetId, GameActionType.Combat);
        var ritualAmount = DynamicVars["RitualStacks"].BaseValue;
        foreach (var enemy in combatState.HittableEnemies.Where(enemy => enemy.Monster is DampCultist).ToList())
            await PowerCmd.Apply<RitualPower>(choiceContext, enemy, ritualAmount, enemy, null);
    }

    private async Task FleeDroppingAll()
    {
        var owner = RequiredOwner;
        var removable = owner.Deck.Cards.Where(card => card.IsRemovable).ToList();
        var toRemove = new List<CardModel>();
        for (var i = 0; i < 2 && removable.Count > 0; i++)
        {
            var chosen = Rng.NextItem(removable);
            if (chosen is null) break;
            removable.Remove(chosen);
            toRemove.Add(chosen);
        }

        if (toRemove.Count > 0)
            await CardPileCmd.RemoveFromDeck(toRemove);

        SetEventFinished(PageDescription("FLEE"));
    }

    private Task KeepLootAndFight()
    {
        var owner = RequiredOwner;
        List<Reward> rewards =
        [
            new GoldReward(DynamicVars.Gold.IntValue, owner),
            new RelicReward(owner),
            new RelicReward(owner)
        ];

        EnterCombatWithoutExitingEvent(CanonicalEncounter, rewards, shouldResumeAfterCombat: false);
        return Task.CompletedTask;
    }

    private async Task FleeWithLoot()
    {
        var owner = RequiredOwner;
        await CardPileCmd.AddCurseToDeck<OldWound>(owner);
        await CardPileCmd.AddCurseToDeck<OldWound>(owner);
        await PlayerCmd.GainGold(DynamicVars.Gold.BaseValue, owner);

        for (var i = 0; i < 2; i++)
        {
            var rarity = Rng.NextItem([RelicRarity.Common, RelicRarity.Uncommon, RelicRarity.Rare]);
            var relic = owner.RelicGrabBag.PullFromFront(rarity, owner.RunState);
            if (relic is not null)
                await RelicCmd.Obtain(relic.ToMutable(), owner);
        }

        SetEventFinished(PageDescription("LOOT_RUN"));
    }

    private async Task TryExplain()
    {
        var owner = RequiredOwner;
        await PlayerCmd.LoseGold(DynamicVars["BailGold"].BaseValue, owner);

        var prefs = new CardSelectorPrefs(
            new LocString("events", $"{Id.Entry}.removePrompt"), 2);
        var selected = (await CardSelectCmd.FromDeckForRemoval(owner, prefs)).ToList();
        if (selected.Count > 0)
            await CardPileCmd.RemoveFromDeck(selected);

        await CardPileCmd.AddCurseToDeck<Shackles>(owner);
        SetEventFinished(PageDescription("EXPLAIN"));
    }
}
