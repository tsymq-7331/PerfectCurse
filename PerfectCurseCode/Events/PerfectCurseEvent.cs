using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Players;

namespace PerfectCurse.Events;

public abstract class PerfectCurseEvent : CustomEventModel
{
    protected Player RequiredOwner =>
        Owner ?? throw new InvalidOperationException($"{GetType().Name} requires an active Owner.");
}
