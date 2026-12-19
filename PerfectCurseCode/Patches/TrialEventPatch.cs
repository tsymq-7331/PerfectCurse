using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using PerfectCurse.Cards.Curses;

namespace PerfectCurse.Patches;

internal static class TrialEventPatch
{
    private sealed class TrialRunState
    {
        public int CompletedTrials;
        public readonly HashSet<int> SeenCases = [];
    }

    private static readonly ConditionalWeakTable<Trial, TrialRunState> States = new();

    private static readonly MethodInfo SetEventStateMethod =
        AccessTools.Method(typeof(EventModel), "SetEventState", [typeof(LocString), typeof(IEnumerable<EventOption>)])!;

    private static readonly MethodInfo SetEventFinishedMethod =
        AccessTools.Method(typeof(EventModel), "SetEventFinished", [typeof(LocString)])!;

    private static readonly MethodInfo AddVfxAnchoredToPortraitMethod =
        AccessTools.Method(typeof(Trial), "AddVfxAnchoredToPortrait", [typeof(string)])!;

    private static readonly MethodInfo SetTrialFinishedMethod =
        AccessTools.Method(typeof(Trial), "SetTrialFinished", [typeof(string)])!;

    private static readonly MethodInfo AcceptMethod = AccessTools.Method(typeof(Trial), "Accept")!;
    private static readonly MethodInfo MerchantGuiltyMethod = AccessTools.Method(typeof(Trial), "MerchantGuilty")!;
    private static readonly MethodInfo MerchantInnocentMethod = AccessTools.Method(typeof(Trial), "MerchantInnocent")!;
    private static readonly MethodInfo NobleGuiltyMethod = AccessTools.Method(typeof(Trial), "NobleGuilty")!;
    private static readonly MethodInfo NobleInnocentMethod = AccessTools.Method(typeof(Trial), "NobleInnocent")!;
    private static readonly MethodInfo NondescriptGuiltyMethod = AccessTools.Method(typeof(Trial), "NondescriptGuilty")!;
    private static readonly MethodInfo NondescriptInnocentMethod = AccessTools.Method(typeof(Trial), "NondescriptInnocent")!;

    private static readonly PropertyInfo? TrialStartedPathProp =
        AccessTools.Property(typeof(Trial), "TrialStartedPath");

    private static readonly FieldInfo? MerchantVfxField = AccessTools.Field(typeof(Trial), "_trialMerchantVfx");
    private static readonly FieldInfo? NobleVfxField = AccessTools.Field(typeof(Trial), "_trialNobleVfx");
    private static readonly FieldInfo? NondescriptVfxField = AccessTools.Field(typeof(Trial), "_trialNondescriptVfx");

    private static Func<Task> BindTaskMethod(Trial trial, MethodInfo method) =>
        () => (Task)method.Invoke(trial, null)!;

    private static void CallSetEventState(EventModel ev, LocString desc, IEnumerable<EventOption> options) =>
        SetEventStateMethod.Invoke(ev, [desc, options]);

    private static void CallSetEventFinished(EventModel ev, LocString desc) =>
        SetEventFinishedMethod.Invoke(ev, [desc]);

    private static void CallSetTrialFinished(Trial trial, string resultLocKey) =>
        SetTrialFinishedMethod.Invoke(trial, [resultLocKey]);

    [HarmonyPatch(typeof(Trial), "Accept")]
    private static class AcceptPatch
    {
        private static bool Prefix(Trial __instance, ref Task __result)
        {
            __result = StartNextTrialCase(__instance);
            return false;
        }
    }

    [HarmonyPatch(typeof(Trial), "Reject")]
    private static class RejectPatch
    {
        private static bool Prefix(Trial __instance, ref Task __result)
        {
            var acceptOption = new EventOption(
                __instance,
                BindTaskMethod(__instance, AcceptMethod),
                "TRIAL.pages.REJECT.options.ACCEPT");

            var rejectOption = new EventOption(
                __instance,
                () => RejectWithSelfDestructionAsync(__instance),
                "TRIAL.pages.REJECT.options.PERFECTCURSE_REJECT_SELFDESTRUCT",
                HoverTipFactory.FromCardWithCardHoverTips<SelfDestruction>());

            var desc = new LocString("events", "TRIAL.pages.REJECT.description");
            CallSetEventState(__instance, desc, [acceptOption, rejectOption]);
            __result = Task.CompletedTask;
            return false;
        }
    }

    [HarmonyPatch(typeof(Trial), "SetTrialFinished")]
    private static class SetTrialFinishedPatch
    {
        private static bool Prefix(Trial __instance, string trialResultLoc)
        {
            var state = States.GetOrCreateValue(__instance);
            if (state.CompletedTrials >= 1)
                return true;

            state.CompletedTrials = 1;
            var resultText = new LocString("events", trialResultLoc).GetRawText();
            var desc = new LocString("events", "TRIAL.pages.PERFECTCURSE_NEXT_TRIAL.description");
            desc.Add(new StringVar("TrialResult", resultText));

            var continueOption = new EventOption(
                __instance,
                () => StartNextTrialCase(__instance),
                "TRIAL.pages.PERFECTCURSE_NEXT_TRIAL.options.CONTINUE");

            CallSetEventState(__instance, desc, [continueOption]);
            return false;
        }
    }

    private static Task StartNextTrialCase(Trial trial)
    {
        var state = States.GetOrCreateValue(trial);

        if (trial.Owner is not null && LocalContext.IsMe(trial.Owner))
            NEventRoom.Instance?.Layout?.RemoveNodesOnPortrait();

        var availableCases = new List<int> { 0, 1, 2 }.Where(c => !state.SeenCases.Contains(c)).ToList();
        if (availableCases.Count == 0)
            availableCases = [0, 1, 2];

        var chosenCase = availableCases[trial.Rng.NextInt(availableCases.Count)];
        state.SeenCases.Add(chosenCase);

        string? vfxPath;
        string storyLocKey;
        List<EventOption> options;

        switch (chosenCase)
        {
            case 0:
                vfxPath = MerchantVfxField?.GetValue(null) as string;
                storyLocKey = "TRIAL.pages.MERCHANT.description";
                options =
                [
                    new EventOption(
                        trial,
                        BindTaskMethod(trial, MerchantGuiltyMethod),
                        "TRIAL.pages.MERCHANT.options.GUILTY",
                        HoverTipFactory.FromCardWithCardHoverTips<Regret>()),
                    new EventOption(
                        trial,
                        BindTaskMethod(trial, MerchantInnocentMethod),
                        "TRIAL.pages.MERCHANT.options.INNOCENT",
                        HoverTipFactory.FromCardWithCardHoverTips<Shame>()),
                    new EventOption(
                        trial,
                        () => MerchantDislikeAsync(trial),
                        "TRIAL.pages.MERCHANT.options.PERFECTCURSE_DISLIKE_MERCHANT",
                        HoverTipFactory.FromCardWithCardHoverTips<Prejudice>())
                ];
                break;

            case 1:
                vfxPath = NobleVfxField?.GetValue(null) as string;
                storyLocKey = "TRIAL.pages.NOBLE.description";
                options =
                [
                    new EventOption(
                        trial,
                        BindTaskMethod(trial, NobleGuiltyMethod),
                        "TRIAL.pages.NOBLE.options.GUILTY"),
                    new EventOption(
                        trial,
                        BindTaskMethod(trial, NobleInnocentMethod),
                        "TRIAL.pages.NOBLE.options.INNOCENT",
                        HoverTipFactory.FromCardWithCardHoverTips<Regret>())
                ];
                break;

            default:
                vfxPath = NondescriptVfxField?.GetValue(null) as string;
                storyLocKey = "TRIAL.pages.NONDESCRIPT.description";
                options =
                [
                    new EventOption(
                        trial,
                        BindTaskMethod(trial, NondescriptGuiltyMethod),
                        "TRIAL.pages.NONDESCRIPT.options.GUILTY",
                        HoverTipFactory.FromCardWithCardHoverTips<Doubt>()),
                    new EventOption(
                        trial,
                        BindTaskMethod(trial, NondescriptInnocentMethod),
                        "TRIAL.pages.NONDESCRIPT.options.INNOCENT",
                        HoverTipFactory.FromCardWithCardHoverTips<Doubt>()
                            .Concat([HoverTipFactory.Static(StaticHoverTip.Transform)])),
                    new EventOption(
                        trial,
                        () => NondescriptAcceptOfferingAsync(trial),
                        "TRIAL.pages.NONDESCRIPT.options.PERFECTCURSE_ACCEPT_OFFERING",
                        HoverTipFactory.FromCardWithCardHoverTips<Lust>())
                ];
                break;
        }

        if (!string.IsNullOrEmpty(vfxPath))
            AddVfxAnchoredToPortraitMethod.Invoke(trial, [vfxPath]);

        if (trial.Owner is not null && LocalContext.IsMe(trial.Owner))
        {
            var portraitPath = TrialStartedPathProp?.GetValue(null) as string;
            if (!string.IsNullOrEmpty(portraitPath))
                NEventRoom.Instance?.SetPortrait(PreloadManager.Cache.GetTexture2D(portraitPath));
        }

        var description = new LocString("events", "TRIAL.trialFormat");
        description.Add(new StringVar("TrialStory", new LocString("events", storyLocKey).GetRawText()));
        CallSetEventState(trial, description, options);
        return Task.CompletedTask;
    }

    private static async Task RejectWithSelfDestructionAsync(Trial trial)
    {
        var owner = trial.Owner;
        if (owner is null) return;

        await CardPileCmd.AddCurseToDeck<SelfDestruction>(owner);

        if (owner.Gold > 0)
            await PlayerCmd.LoseGold(owner.Gold, owner, GoldLossType.Lost);

        foreach (var potion in owner.Potions.ToList())
            await PotionCmd.Discard(potion);

        foreach (var relic in owner.Relics.ToList())
            await RelicCmd.Remove(relic);

        var maxHpGain = owner.Creature.MaxHp;
        if (maxHpGain > 0)
            await CreatureCmd.GainMaxHp(owner.Creature, maxHpGain);

        CallSetEventFinished(trial, new LocString("events", "TRIAL.pages.PERFECTCURSE_REJECT_SELFDESTRUCT.description"));
    }

    private static async Task NondescriptAcceptOfferingAsync(Trial trial)
    {
        var owner = trial.Owner;
        if (owner is null) return;

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.RemoveSelectionPrompt, 2);
        var selected = await CardSelectCmd.FromDeckForRemoval(owner, prefs);
        var cardsToRemove = selected.ToList();
        if (cardsToRemove.Count > 0)
            await CardPileCmd.RemoveFromDeck(cardsToRemove);

        await CardPileCmd.AddCurseToDeck<Lust>(owner);
        CallSetTrialFinished(trial, "TRIAL.pages.PERFECTCURSE_NONDESCRIPT_OFFERING.description");
    }

    private static async Task MerchantDislikeAsync(Trial trial)
    {
        var owner = trial.Owner;
        if (owner is null) return;

        var ownedIds = owner.Relics.Select(r => r.Id).ToHashSet();
        var ancientPool = ModelDb.AllRelics
            .Where(r => r.Rarity == RelicRarity.Ancient && !ownedIds.Contains(r.Id))
            .ToList();

        var chosen = ancientPool.Count > 0
            ? trial.Rng.NextItem(ancientPool)
            : RelicFactory.PullNextRelicFromFront(owner, trial.Rng);

        if (chosen is not null)
            await RelicCmd.Obtain(chosen.ToMutable(), owner);

        await CardPileCmd.AddCurseToDeck<Prejudice>(owner);
        CallSetTrialFinished(trial, "TRIAL.pages.PERFECTCURSE_MERCHANT_DISLIKE.description");
    }
}
