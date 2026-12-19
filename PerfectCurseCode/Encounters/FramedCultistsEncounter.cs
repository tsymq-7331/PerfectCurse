using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Rooms;

namespace PerfectCurse.Encounters;

public sealed class FramedCultistsEncounter : CustomEncounterModel
{
    public FramedCultistsEncounter() : base(RoomType.Elite, autoAdd: false) { }

    public override bool IsValidForAct(ActModel act) => act is Underdocks;

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
        [ModelDb.Monster<DampCultist>()];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters() =>
    [
        (ModelDb.Monster<DampCultist>().ToMutable(), null),
        (ModelDb.Monster<DampCultist>().ToMutable(), null),
        (ModelDb.Monster<DampCultist>().ToMutable(), null)
    ];
}
