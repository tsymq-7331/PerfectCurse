using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Rooms;

namespace PerfectCurse.Encounters;

public sealed class ColosseumArenaEncounter : CustomEncounterModel
{
    public ColosseumArenaEncounter() : base(RoomType.Boss, autoAdd: false) { }

    public override bool IsValidForAct(ActModel act) => false;

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<FlailKnight>(),
        ModelDb.Monster<MagiKnight>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters() =>
    [
        (ModelDb.Monster<FlailKnight>().ToMutable(), null),
        (ModelDb.Monster<MagiKnight>().ToMutable(), null)
    ];
}
