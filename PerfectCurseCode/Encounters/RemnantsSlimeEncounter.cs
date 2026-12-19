using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Rooms;

namespace PerfectCurse.Encounters;

public sealed class RemnantsSlimeEncounter : CustomEncounterModel
{
    public RemnantsSlimeEncounter() : base(RoomType.Elite, autoAdd: false) { }

    public override bool IsValidForAct(ActModel act) => act is Glory;

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
        [ModelDb.Monster<SlimedBerserker>()];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters() =>
    [
        (ModelDb.Monster<SlimedBerserker>().ToMutable(), null),
        (ModelDb.Monster<SlimedBerserker>().ToMutable(), null)
    ];
}
