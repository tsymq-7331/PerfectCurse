using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using PerfectCurse.Cards.Curses;

namespace PerfectCurse.Patches;

internal static class VanillaEventsPatch
{
    private const string CaveSetFireOptionKey = "FIELD_OF_MAN_SIZED_HOLES.pages.INITIAL.options.PERFECTCURSE_SET_FIRE";
    private const string CaveSetFireDescKey = "FIELD_OF_MAN_SIZED_HOLES.pages.PERFECTCURSE_SET_FIRE.description";

    private const string BridgeGadgetOptionKey = "SLIPPERY_BRIDGE.pages.INITIAL.options.PERFECTCURSE_TRY_GADGET";
    private const string BridgeGadgetDescKey = "SLIPPERY_BRIDGE.pages.PERFECTCURSE_TRY_GADGET.description";

    private sealed class ConveyorGluttonyState
    {
        public int EatCount;
        public float GluttonyChance = 0.10f;
    }

    private static readonly ConditionalWeakTable<EndlessConveyor, ConveyorGluttonyState> ConveyorStates = new();

    private static readonly MethodInfo SetEventFinishedMethod =
        AccessTools.Method(typeof(EventModel), "SetEventFinished", [typeof(LocString)])!;

    private static void CallSetEventFinished(EventModel ev, LocString desc) =>
        SetEventFinishedMethod.Invoke(ev, [desc]);

    // 1. 食物工厂（无尽传送带）：进食 5 次后，第 6 次起每次进食额外有概率获得“暴食”（10% 起，每次 +5%，获得后重置为 10%）
    [HarmonyPatch(typeof(EndlessConveyor), "GrabSomethingOffTheBelt")]
    private static class EndlessConveyorGluttonyPatch
    {
        private static void Postfix(EndlessConveyor __instance, ref Task __result)
        {
            __result = WrapGrabAsync(__instance, __result);
        }

        private static async Task WrapGrabAsync(EndlessConveyor conveyor, Task originalTask)
        {
            await originalTask;

            var owner = conveyor.Owner;
            if (owner is null) return;

            var state = ConveyorStates.GetOrCreateValue(conveyor);
            state.EatCount++;
            if (state.EatCount < 6) return;

            if (conveyor.Rng.NextFloat() < state.GluttonyChance)
            {
                await CardPileCmd.AddCurseToDeck<Gluttony>(owner);
                state.GluttonyChance = 0.10f;
            }
            else
            {
                state.GluttonyChance = Math.Min(1.0f, state.GluttonyChance + 0.05f);
            }
        }
    }

    // 2. 山洞（人形洞穴之地）：新增选项“放火烧”——随机移除 1 张牌，将“烈火焚身”加入牌组
    [HarmonyPatch(typeof(FieldOfManSizedHoles), "GenerateInitialOptions")]
    private static class FieldOfManSizedHolesPatch
    {
        private static void Postfix(FieldOfManSizedHoles __instance, ref IReadOnlyList<EventOption> __result)
        {
            if (__result.Any(o => o.TextKey == CaveSetFireOptionKey))
                return;

            var list = __result.ToList();
            list.Add(new EventOption(
                __instance,
                () => SetFireAsync(__instance),
                CaveSetFireOptionKey,
                HoverTipFactory.FromCardWithCardHoverTips<BurningAlive>()));
            __result = list;
        }

        private static async Task SetFireAsync(FieldOfManSizedHoles ev)
        {
            var owner = ev.Owner;
            if (owner is null) return;

            var removable = owner.Deck.Cards.Where(c => c.IsRemovable).ToList();
            if (removable.Count > 0)
            {
                var chosen = ev.Rng.NextItem(removable);
                if (chosen is not null)
                    await CardPileCmd.RemoveFromDeck(chosen);
            }

            await CardPileCmd.AddCurseToDeck<BurningAlive>(owner);
            CallSetEventFinished(ev, new LocString("events", CaveSetFireDescKey));
        }
    }

    // 3. 桥（滑脚木桥）：新增选项“尝试桥边小玩意”——移除 1 张牌，将“失重”加入牌组
    [HarmonyPatch(typeof(SlipperyBridge), "GenerateInitialOptions")]
    private static class SlipperyBridgeInitialPatch
    {
        private static void Postfix(SlipperyBridge __instance, ref IReadOnlyList<EventOption> __result)
        {
            if (__result.Any(o => o.TextKey == BridgeGadgetOptionKey))
                return;

            var list = __result.ToList();
            list.Add(CreateBridgeGadgetOption(__instance));
            __result = list;
        }
    }

    [HarmonyPatch(typeof(EventModel), "SetEventState", [typeof(LocString), typeof(IEnumerable<EventOption>)])]
    private static class SlipperyBridgeHoldOnPatch
    {
        private static void Prefix(EventModel __instance, [HarmonyArgument(1)] ref IEnumerable<EventOption> eventOptions)
        {
            if (__instance is not SlipperyBridge bridge) return;

            var list = eventOptions.ToList();
            if (list.Any(o => o.TextKey == BridgeGadgetOptionKey)) return;
            if (!list.Any(o => o.TextKey == "SLIPPERY_BRIDGE.pages.INITIAL.options.OVERCOME")) return;

            list.Add(CreateBridgeGadgetOption(bridge));
            eventOptions = list;
        }
    }

    private static EventOption CreateBridgeGadgetOption(SlipperyBridge bridge) =>
        new(
            bridge,
            () => TryBridgeGadgetAsync(bridge),
            BridgeGadgetOptionKey,
            HoverTipFactory.FromCardWithCardHoverTips<Weightlessness>());

    private static async Task TryBridgeGadgetAsync(SlipperyBridge bridge)
    {
        var owner = bridge.Owner;
        if (owner is null) return;

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.RemoveSelectionPrompt, 1);
        var selected = await CardSelectCmd.FromDeckForRemoval(owner, prefs);
        var toRemove = selected.ToList();
        if (toRemove.Count > 0)
            await CardPileCmd.RemoveFromDeck(toRemove);

        await CardPileCmd.AddCurseToDeck<Weightlessness>(owner);
        CallSetEventFinished(bridge, new LocString("events", BridgeGadgetDescKey));
    }
}
