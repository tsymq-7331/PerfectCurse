using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(DefectRelicPool))]
public sealed class AcceleratorCoil : PerfectCurseRelic
{
    private bool _isTriggering;

    public override RelicRarity Rarity => RelicRarity.Shop;

    public override async Task AfterOrbChanneled(PlayerChoiceContext choiceContext, Player player, OrbModel orb)
    {
        if (player != Owner || _isTriggering || orb.HasBeenRemovedFromState) return;

        _isTriggering = true;
        try
        {
            Flash();
            await OrbCmd.Passive(choiceContext, orb, null, countAffectedByHooks: false);
            if (!orb.HasBeenRemovedFromState)
                await OrbCmd.EvokeLast(choiceContext, Owner, dequeue: true);
        }
        finally
        {
            _isTriggering = false;
        }
    }
}
