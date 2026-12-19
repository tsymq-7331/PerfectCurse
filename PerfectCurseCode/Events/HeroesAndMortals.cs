using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Models.Cards;
using PerfectCurse.Cards.Curses;
using PerfectCurse.Extensions;
using PerfectCurse.Relics.Standard;

namespace PerfectCurse.Events;

public sealed class HeroesAndMortals : PerfectCurseEvent
{
    public override ActModel[] Acts => [ModelDb.Act<Hive>()];
    public override string? CustomInitialPortraitPath => "pride.png".CardPortrait(big: true);

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        var selfOption = RequiredOwner.Relics.Count > 15
            ? Option(ChooseMyself)
            : LockedOption("CHOOSE_MYSELF_LOCKED");

        return
        [
            Option(ChooseMortals),
            Option(ChooseHeroes),
            selfOption
        ];
    }

    private async Task ChooseMortals()
    {
        var owner = RequiredOwner;
        var prefs = new CardSelectorPrefs(
            new LocString("events", $"{Id.Entry}.removePrompt"), 2);
        var selected = (await CardSelectCmd.FromDeckForRemoval(owner, prefs)).ToList();
        if (selected.Count > 0)
            await CardPileCmd.RemoveFromDeck(selected);

        await CardPileCmd.AddCurseToDeck<SelfAbasement>(owner);
        SetEventFinished(PageDescription("DONE"));
    }

    private async Task ChooseHeroes()
    {
        var owner = RequiredOwner;
        for (var i = 0; i < 2; i++)
        {
            var rarity = Rng.NextItem([RelicRarity.Common, RelicRarity.Uncommon, RelicRarity.Rare]);
            var relic = owner.RelicGrabBag.PullFromFront(rarity, owner.RunState);
            if (relic is not null)
                await RelicCmd.Obtain(relic.ToMutable(), owner);
        }

        await CardPileCmd.AddCurseToDeck<Shame>(owner);
        SetEventFinished(PageDescription("DONE"));
    }

    private async Task ChooseMyself()
    {
        var owner = RequiredOwner;
        await RelicCmd.Obtain(ModelDb.Relic<SovereignDiadem>().ToMutable(), owner);
        await CardPileCmd.AddCurseToDeck<Pride>(owner);
        SetEventFinished(PageDescription("DONE"));
    }
}
