using System.Drawing;

namespace POECraftMaster.Crafting;

public sealed record CraftOptions
{
    public CraftMode Mode { get; init; }
    public string Affixes { get; init; } = "";
    public int RequiredMatches { get; init; } = 1;
    public int IntervalMs { get; init; } = 100;
    public bool UseAugmentation { get; init; }
    public int MaxAttempts { get; init; } = 1000;
    public int[] SelectedSlots { get; init; } = [];
    // Inventory positions use the game client; currency positions use the user-selected stash region.
    public RelativePoint InventoryOrigin { get; init; }
    public RelativePoint InventoryStep { get; init; }
    public RelativePoint ScrollFragment { get; init; }
    public RelativePoint PortalScroll { get; init; }
    public RelativePoint TransmutationShard { get; init; }
    public RelativePoint AlterationShard { get; init; }
    public RelativePoint FracturingOrb { get; init; }
    public RelativePoint FracturingShard { get; init; }
    public RelativePoint JewellersOrb { get; init; }
    public RelativePoint AncientOrb { get; init; }
    public RelativePoint ChromaticOrb { get; init; }
    public RelativePoint HinekorasLock { get; init; }
    public RelativePoint EnkindlingOrb { get; init; }
    public RelativePoint InstillingOrb { get; init; }
    public RelativePoint ExaltedOrb { get; init; }
    public RelativePoint MirrorShard { get; init; }
    public RelativePoint BlacksmithsWhetstone { get; init; }
    public RelativePoint ArmourersScrap { get; init; }
    public RelativePoint GlassblowersBauble { get; init; }
    public RelativePoint GemcuttersPrism { get; init; }
    public RelativePoint RegalOrb { get; init; }
    public RelativePoint AlchemyShard { get; init; }
    public RelativePoint ChaosOrb { get; init; }
    public RelativePoint BlessedOrb { get; init; }
    public RelativePoint DivineOrb { get; init; }
    public RelativePoint SacredOrb { get; init; }
    public RelativePoint VaalOrb { get; init; }
    public RelativePoint VeiledExaltedOrb { get; init; }
    public RelativePoint VeiledChaosOrb { get; init; }
    public RelativePoint OrbOfAugmentation { get; init; }
    public RelativePoint OrbOfChance { get; init; }
    public RelativePoint MirrorOfKalandra { get; init; }
    public RelativePoint ScrollOfWisdom { get; init; }
    public RelativePoint OrbOfTransmutation { get; init; }
    public RelativePoint OrbOfAlteration { get; init; }
    public RelativePoint OrbOfAnnulment { get; init; }
    public RelativePoint OrbOfBinding { get; init; }
    public RelativePoint OrbOfFusing { get; init; }
    public RelativePoint OrbOfScouring { get; init; }
    public RelativePoint OrbOfRegret { get; init; }
    public RelativePoint OrbOfUnmaking { get; init; }
    public RelativePoint StackedDeck { get; init; }
    public RelativePoint ReflectingMist { get; init; }
    public RelativePoint ItemSlot { get; init; }
    public RelativePoint CustomSolt0 { get; init; }
    public RelativePoint CustomSolt1 { get; init; }
    public RelativePoint CustomSolt2 { get; init; }
    public RelativePoint CustomSolt3 { get; init; }
    public RelativePoint CustomSolt4 { get; init; }
    public RelativePoint CustomSolt5 { get; init; }
    public RelativePoint CustomSolt6 { get; init; }
    public RelativePoint CustomSolt7 { get; init; }
    public RelativePoint CustomSolt8 { get; init; }
    public RelativePoint CustomSolt9 { get; init; }
    public RelativePoint CustomSolt10 { get; init; }
    public RelativePoint CustomSolt11 { get; init; }
    public RelativePoint CustomSolt12 { get; init; }
    public RelativePoint CustomSolt13 { get; init; }
    public RelativePoint DefaultButton { get; init; }
    public RelativePoint MemoryOfLoneliness { get; init; }
    public RelativePoint MemoryOfTrauma { get; init; }
    public RelativePoint MemoryOfReverence { get; init; }
    public RelativePoint OrbOfRemembrance { get; init; }
    public RelativePoint OrbOfIntention { get; init; }
    public RelativePoint OrbOfUnravelling { get; init; }
    public RelativePoint MavensChiselOfProcurement { get; init; }
    public RelativePoint MavensChiselOfProliferation { get; init; }
    public RelativePoint MavensChiselOfThreads { get; init; }
    public RelativePoint MavensChiselOfDivination { get; init; }
    public RelativePoint DivineVessel { get; init; }
    public RelativePoint MavensChiselOfAvarice { get; init; }
    public RelativePoint HuntersExaltedOrb { get; init; }
    public RelativePoint CrusadersExaltedOrb { get; init; }
    public RelativePoint ShapersExaltedOrb { get; init; }
    public RelativePoint RedeemersExaltedOrb { get; init; }
    public RelativePoint WarlordsExaltedOrb { get; init; }
    public RelativePoint EldersExaltedOrb { get; init; }
    public RelativePoint OrbOfDominance { get; init; }
    public RelativePoint AwakenersOrb { get; init; }
    public RelativePoint LightlessAstrolabe { get; init; }
    public RelativePoint GraspingAstrolabe { get; init; }
    public RelativePoint NamelessAstrolabe { get; init; }
    public RelativePoint FungalAstrolabe { get; init; }
    public RelativePoint ChaoticAstrolabe { get; init; }
    public RelativePoint TimelessAstrolabe { get; init; }
    public RelativePoint RunicAstrolabe { get; init; }
    public RelativePoint ImmortalAstrolabe { get; init; }
    public RelativePoint FeralAstrolabe { get; init; }
    public RelativePoint RoyalAstrolabe { get; init; }
    public RelativePoint EldritchChaosOrb { get; init; }
    public RelativePoint EldritchExaltedOrb { get; init; }
    public RelativePoint EldritchOrbOfAnnulment { get; init; }
    public RelativePoint OrbOfConflict { get; init; }
    public RelativePoint LesserEldritchEmber { get; init; }
    public RelativePoint GreaterEldritchEmber { get; init; }
    public RelativePoint GrandEldritchEmber { get; init; }
    public RelativePoint ExceptionalEldritchEmber { get; init; }
    public RelativePoint LesserEldritchIchor { get; init; }
    public RelativePoint GreaterEldritchIchor { get; init; }
    public RelativePoint GrandEldritchIchor { get; init; }
    public RelativePoint ExceptionalEldritchIchor { get; init; }
    public RelativePoint OtherworldlyButton { get; init; }
    public RelativePoint WildCrystallisedLifeforce { get; init; }
    public RelativePoint VividCrystallisedLifeforce { get; init; }
    public RelativePoint PrimalCrystallisedLifeforce { get; init; }
    public RelativePoint SacredCrystallisedLifeforce { get; init; }
    public RelativePoint FoulbornOrbOfAugmentation { get; init; }
    public RelativePoint FoulbornRegalOrb { get; init; }
    public RelativePoint FoulbornExaltedOrb { get; init; }
    public RelativePoint FleshOfXesht { get; init; }
    public RelativePoint CrystallisedRancour { get; init; }
    public RelativePoint VolatileVaalOrb { get; init; }
    public RelativePoint TaintedDivineTeardrop { get; init; }
    public RelativePoint TaintedMythicOrb { get; init; }
    public RelativePoint TaintedBlacksmithsWhetstone { get; init; }
    public RelativePoint TaintedArmourersScrap { get; init; }
    public RelativePoint TaintedExaltedOrb { get; init; }
    public RelativePoint TaintedChaosOrb { get; init; }
    public RelativePoint TaintedJewellersOrb { get; init; }
    public RelativePoint TaintedChromaticOrb { get; init; }
    public RelativePoint TaintedOrbOfFusing { get; init; }
    public RelativePoint RefractingFog { get; init; }
    public RelativePoint RoyalVisage { get; init; }
    public RelativePoint TemperingOrb { get; init; }
    public RelativePoint TailoringOrb { get; init; }
    public RelativePoint SoulCoreOfInstability { get; init; }
    public RelativePoint SoulCoreOfMight { get; init; }
    public RelativePoint SoulCoreOfFinesse { get; init; }
    public RelativePoint SoulCoreOfIntellect { get; init; }
    public RelativePoint KaruiEnshroudingCrystal { get; init; }
    public RelativePoint ImperialEnshroudingCrystal { get; init; }
    public RelativePoint VaalEnshroudingCrystal { get; init; }
    public RelativePoint TemplarEnshroudingCrystal { get; init; }
    public RelativePoint MarakethEnshroudingCrystal { get; init; }
    public RelativePoint AfarudEnshroudingCrystal { get; init; }
    public RelativePoint AllflameEmberOfKulemak { get; init; }
    public RelativePoint AllflameEmberOfResplendence { get; init; }
    public RelativePoint AllflameEmberOfPropagation { get; init; }
    public RelativePoint AllflameEmberOfFlesh { get; init; }
    public RelativePoint AllflameEmberOfTheWildwood { get; init; }
    public RelativePoint AllflameEmberOfTheEthereal { get; init; }
    public RelativePoint AllflameEmberOfTheGilded { get; init; }
    public RelativePoint AllflameEmberOfToads { get; init; }
    public RelativePoint AllflameEmberOfTheCloister { get; init; }
    public RelativePoint AllflameEmberOfTheMultitude { get; init; }
    public RelativePoint AllflameEmberOfTheDivine { get; init; }
    public RelativePoint SeasonButton { get; init; }

    // Legacy inventory indices are column-major: column * 5 + row.
    public RelativePoint SlotPoint(int index) => POECraftMaster.Modules.Bag.BagManager.Instance
        .GetSlotPoint(index, InventoryOrigin, InventoryStep);

    public string? Validate()
    {
        if (!Enum.IsDefined(Mode)) return "无效的制作模式。";
        if (SelectedSlots is null || SelectedSlots.Length == 0
            || SelectedSlots.Any(slot => !POECraftMaster.Modules.Bag.BagManager.Instance.IsValidSlot(slot)))
            return "请先选择有效的背包格子。";
        if (IntervalMs is < 50 or > 2000) return "操作间隔应为 50～2000 毫秒。";
        if (MaxAttempts is < 1 or > 100000) return "次数上限应为 1～100000。";
        if (!InventoryOrigin.IsValid || !InventoryStep.IsValid || !ScrollFragment.IsValid
            || !PortalScroll.IsValid || !TransmutationShard.IsValid || !AlterationShard.IsValid
            || !FracturingOrb.IsValid
            || !FracturingShard.IsValid
            || !JewellersOrb.IsValid
            || !AncientOrb.IsValid
            || !ChromaticOrb.IsValid
            || !HinekorasLock.IsValid
            || !EnkindlingOrb.IsValid
            || !InstillingOrb.IsValid
            || !ExaltedOrb.IsValid
            || !MirrorShard.IsValid
            || !BlacksmithsWhetstone.IsValid
            || !ArmourersScrap.IsValid
            || !GlassblowersBauble.IsValid
            || !GemcuttersPrism.IsValid
            || !RegalOrb.IsValid
            || !AlchemyShard.IsValid
            || !ChaosOrb.IsValid
            || !BlessedOrb.IsValid
            || !DivineOrb.IsValid
            || !SacredOrb.IsValid
            || !VaalOrb.IsValid
            || !VeiledExaltedOrb.IsValid
            || !VeiledChaosOrb.IsValid
            || !OrbOfAugmentation.IsValid
            || !OrbOfChance.IsValid
            || !MirrorOfKalandra.IsValid
            || !ScrollOfWisdom.IsValid
            || !OrbOfTransmutation.IsValid
            || !OrbOfAlteration.IsValid
            || !OrbOfAnnulment.IsValid
            || !OrbOfBinding.IsValid
            || !OrbOfFusing.IsValid
            || !OrbOfScouring.IsValid
            || !OrbOfRegret.IsValid
            || !OrbOfUnmaking.IsValid
            || !StackedDeck.IsValid
            || !ReflectingMist.IsValid
            || !ItemSlot.IsValid
            || !CustomSolt0.IsValid
            || !CustomSolt1.IsValid
            || !CustomSolt2.IsValid
            || !CustomSolt3.IsValid
            || !CustomSolt4.IsValid
            || !CustomSolt5.IsValid
            || !CustomSolt6.IsValid
            || !CustomSolt7.IsValid
            || !CustomSolt8.IsValid
            || !CustomSolt9.IsValid
            || !CustomSolt10.IsValid
            || !CustomSolt11.IsValid
            || !CustomSolt12.IsValid
            || !CustomSolt13.IsValid
            || !DefaultButton.IsValid
            || !MemoryOfLoneliness.IsValid
            || !MemoryOfTrauma.IsValid
            || !MemoryOfReverence.IsValid
            || !OrbOfRemembrance.IsValid
            || !OrbOfIntention.IsValid
            || !OrbOfUnravelling.IsValid
            || !MavensChiselOfProcurement.IsValid
            || !MavensChiselOfProliferation.IsValid
            || !MavensChiselOfThreads.IsValid
            || !MavensChiselOfDivination.IsValid
            || !DivineVessel.IsValid
            || !MavensChiselOfAvarice.IsValid
            || !HuntersExaltedOrb.IsValid
            || !CrusadersExaltedOrb.IsValid
            || !ShapersExaltedOrb.IsValid
            || !RedeemersExaltedOrb.IsValid
            || !WarlordsExaltedOrb.IsValid
            || !EldersExaltedOrb.IsValid
            || !OrbOfDominance.IsValid
            || !AwakenersOrb.IsValid
            || !LightlessAstrolabe.IsValid
            || !GraspingAstrolabe.IsValid
            || !NamelessAstrolabe.IsValid
            || !FungalAstrolabe.IsValid
            || !ChaoticAstrolabe.IsValid
            || !TimelessAstrolabe.IsValid
            || !RunicAstrolabe.IsValid
            || !ImmortalAstrolabe.IsValid
            || !FeralAstrolabe.IsValid
            || !RoyalAstrolabe.IsValid
            || !EldritchChaosOrb.IsValid
            || !EldritchExaltedOrb.IsValid
            || !EldritchOrbOfAnnulment.IsValid
            || !OrbOfConflict.IsValid
            || !LesserEldritchEmber.IsValid
            || !GreaterEldritchEmber.IsValid
            || !GrandEldritchEmber.IsValid
            || !ExceptionalEldritchEmber.IsValid
            || !LesserEldritchIchor.IsValid
            || !GreaterEldritchIchor.IsValid
            || !GrandEldritchIchor.IsValid
            || !ExceptionalEldritchIchor.IsValid
            || !OtherworldlyButton.IsValid
            || !WildCrystallisedLifeforce.IsValid
            || !VividCrystallisedLifeforce.IsValid
            || !PrimalCrystallisedLifeforce.IsValid
            || !SacredCrystallisedLifeforce.IsValid
            || !FoulbornOrbOfAugmentation.IsValid
            || !FoulbornRegalOrb.IsValid
            || !FoulbornExaltedOrb.IsValid
            || !FleshOfXesht.IsValid
            || !CrystallisedRancour.IsValid
            || !VolatileVaalOrb.IsValid
            || !TaintedDivineTeardrop.IsValid
            || !TaintedMythicOrb.IsValid
            || !TaintedBlacksmithsWhetstone.IsValid
            || !TaintedArmourersScrap.IsValid
            || !TaintedExaltedOrb.IsValid
            || !TaintedChaosOrb.IsValid
            || !TaintedJewellersOrb.IsValid
            || !TaintedChromaticOrb.IsValid
            || !TaintedOrbOfFusing.IsValid
            || !RefractingFog.IsValid
            || !RoyalVisage.IsValid
            || !TemperingOrb.IsValid
            || !TailoringOrb.IsValid
            || !SoulCoreOfInstability.IsValid
            || !SoulCoreOfMight.IsValid
            || !SoulCoreOfFinesse.IsValid
            || !SoulCoreOfIntellect.IsValid
            || !KaruiEnshroudingCrystal.IsValid
            || !ImperialEnshroudingCrystal.IsValid
            || !VaalEnshroudingCrystal.IsValid
            || !TemplarEnshroudingCrystal.IsValid
            || !MarakethEnshroudingCrystal.IsValid
            || !AfarudEnshroudingCrystal.IsValid
            || !AllflameEmberOfKulemak.IsValid
            || !AllflameEmberOfResplendence.IsValid
            || !AllflameEmberOfPropagation.IsValid
            || !AllflameEmberOfFlesh.IsValid
            || !AllflameEmberOfTheWildwood.IsValid
            || !AllflameEmberOfTheEthereal.IsValid
            || !AllflameEmberOfTheGilded.IsValid
            || !AllflameEmberOfToads.IsValid
            || !AllflameEmberOfTheCloister.IsValid
            || !AllflameEmberOfTheMultitude.IsValid
            || !AllflameEmberOfTheDivine.IsValid
            || !SeasonButton.IsValid
            || SelectedSlots.Any(slot => !SlotPoint(slot).IsValid)) return "坐标必须在游戏客户区内部。";
        if (Mode == CraftMode.Alteration && (RequiredMatches is < 1 or > 2
            || AffixMatcher.Rules(Affixes).Length < RequiredMatches)) return "有效词缀条数不能少于匹配数量（1～2）。";
        return null;
    }
}
