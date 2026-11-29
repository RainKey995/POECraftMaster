using POECraftMaster.Crafting;
using System.Text.Json;

namespace POECraftMaster.Modules.Configs;

// This DTO is deliberately separate from CraftOptions so the file format can evolve independently.
public sealed record CalibrationPoint
{
    public string CnName { get; init; } = "";
    public required float X { get; init; }
    public required float Y { get; init; }

    public static CalibrationPoint From(RelativePoint point) => new() { X = point.X * 100, Y = point.Y * 100 };
    public RelativePoint ToRelative() => new(X / 100, Y / 100);
}

public sealed record CoordinateConfig
{
    public required int SchemaVersion { get; init; }
    public required string Units { get; init; }
    public CalibrationPoint? InventoryOrigin { get; init; }
    public CalibrationPoint? InventoryStep { get; init; }
    public CalibrationPoint? ScrollFragment { get; init; }
    public CalibrationPoint? OrbOfAugmentation { get; init; }
    public CalibrationPoint? RegalOrb { get; init; }
    public CalibrationPoint? FracturingOrb { get; init; }
    public CalibrationPoint? InstillingOrb { get; init; }
    public CalibrationPoint? EnkindlingOrb { get; init; }
    public CalibrationPoint? FracturingShard { get; init; }
    public CalibrationPoint? AncientOrb { get; init; }
    public CalibrationPoint? OrbOfChance { get; init; }
    public CalibrationPoint? HinekorasLock { get; init; }
    public CalibrationPoint? MirrorOfKalandra { get; init; }
    public CalibrationPoint? DivineOrb { get; init; }
    public CalibrationPoint? MirrorShard { get; init; }
    public CalibrationPoint? ExaltedOrb { get; init; }
    public CalibrationPoint? VeiledExaltedOrb { get; init; }
    public CalibrationPoint? VeiledChaosOrb { get; init; }
    public CalibrationPoint? ScrollOfWisdom { get; init; }
    public CalibrationPoint? PortalScroll { get; init; }
    public CalibrationPoint? OrbOfTransmutation { get; init; }
    public CalibrationPoint? OrbOfAlteration { get; init; }
    public CalibrationPoint? TransmutationShard { get; init; }
    public CalibrationPoint? AlterationShard { get; init; }
    public CalibrationPoint? OrbOfAnnulment { get; init; }
    public CalibrationPoint? BlacksmithsWhetstone { get; init; }
    public CalibrationPoint? ArmourersScrap { get; init; }
    public CalibrationPoint? GlassblowersBauble { get; init; }
    public CalibrationPoint? GemcuttersPrism { get; init; }
    public CalibrationPoint? OrbOfBinding { get; init; }
    public CalibrationPoint? ChaosOrb { get; init; }
    public CalibrationPoint? BlessedOrb { get; init; }
    public CalibrationPoint? SacredOrb { get; init; }
    public CalibrationPoint? AlchemyShard { get; init; }
    public CalibrationPoint? JewellersOrb { get; init; }
    public CalibrationPoint? OrbOfFusing { get; init; }
    public CalibrationPoint? ChromaticOrb { get; init; }
    public CalibrationPoint? OrbOfScouring { get; init; }
    public CalibrationPoint? OrbOfRegret { get; init; }
    public CalibrationPoint? OrbOfUnmaking { get; init; }
    public CalibrationPoint? StackedDeck { get; init; }
    public CalibrationPoint? VaalOrb { get; init; }
    public CalibrationPoint? ReflectingMist { get; init; }
    public CalibrationPoint? ItemSlot { get; init; }
    public CalibrationPoint? CustomSolt0 { get; init; }
    public CalibrationPoint? CustomSolt1 { get; init; }
    public CalibrationPoint? CustomSolt2 { get; init; }
    public CalibrationPoint? CustomSolt3 { get; init; }
    public CalibrationPoint? CustomSolt4 { get; init; }
    public CalibrationPoint? CustomSolt5 { get; init; }
    public CalibrationPoint? CustomSolt6 { get; init; }
    public CalibrationPoint? CustomSolt7 { get; init; }
    public CalibrationPoint? CustomSolt8 { get; init; }
    public CalibrationPoint? CustomSolt9 { get; init; }
    public CalibrationPoint? CustomSolt10 { get; init; }
    public CalibrationPoint? CustomSolt11 { get; init; }
    public CalibrationPoint? CustomSolt12 { get; init; }
    public CalibrationPoint? CustomSolt13 { get; init; }
    public CalibrationPoint? DefaultButton { get; init; }
    public CalibrationPoint? MemoryOfLoneliness { get; init; }
    public CalibrationPoint? MemoryOfTrauma { get; init; }
    public CalibrationPoint? MemoryOfReverence { get; init; }
    public CalibrationPoint? OrbOfRemembrance { get; init; }
    public CalibrationPoint? OrbOfIntention { get; init; }
    public CalibrationPoint? OrbOfUnravelling { get; init; }
    public CalibrationPoint? MavensChiselOfProcurement { get; init; }
    public CalibrationPoint? MavensChiselOfProliferation { get; init; }
    public CalibrationPoint? MavensChiselOfThreads { get; init; }
    public CalibrationPoint? MavensChiselOfDivination { get; init; }
    public CalibrationPoint? DivineVessel { get; init; }
    public CalibrationPoint? MavensChiselOfAvarice { get; init; }
    public CalibrationPoint? HuntersExaltedOrb { get; init; }
    public CalibrationPoint? CrusadersExaltedOrb { get; init; }
    public CalibrationPoint? ShapersExaltedOrb { get; init; }
    public CalibrationPoint? RedeemersExaltedOrb { get; init; }
    public CalibrationPoint? WarlordsExaltedOrb { get; init; }
    public CalibrationPoint? EldersExaltedOrb { get; init; }
    public CalibrationPoint? OrbOfDominance { get; init; }
    public CalibrationPoint? AwakenersOrb { get; init; }
    public CalibrationPoint? LightlessAstrolabe { get; init; }
    public CalibrationPoint? GraspingAstrolabe { get; init; }
    public CalibrationPoint? NamelessAstrolabe { get; init; }
    public CalibrationPoint? FungalAstrolabe { get; init; }
    public CalibrationPoint? ChaoticAstrolabe { get; init; }
    public CalibrationPoint? TimelessAstrolabe { get; init; }
    public CalibrationPoint? RunicAstrolabe { get; init; }
    public CalibrationPoint? ImmortalAstrolabe { get; init; }
    public CalibrationPoint? FeralAstrolabe { get; init; }
    public CalibrationPoint? RoyalAstrolabe { get; init; }
    public CalibrationPoint? EldritchChaosOrb { get; init; }
    public CalibrationPoint? EldritchExaltedOrb { get; init; }
    public CalibrationPoint? EldritchOrbOfAnnulment { get; init; }
    public CalibrationPoint? OrbOfConflict { get; init; }
    public CalibrationPoint? LesserEldritchEmber { get; init; }
    public CalibrationPoint? GreaterEldritchEmber { get; init; }
    public CalibrationPoint? GrandEldritchEmber { get; init; }
    public CalibrationPoint? ExceptionalEldritchEmber { get; init; }
    public CalibrationPoint? LesserEldritchIchor { get; init; }
    public CalibrationPoint? GreaterEldritchIchor { get; init; }
    public CalibrationPoint? GrandEldritchIchor { get; init; }
    public CalibrationPoint? ExceptionalEldritchIchor { get; init; }
    public CalibrationPoint? OtherworldlyButton { get; init; }
    public CalibrationPoint? WildCrystallisedLifeforce { get; init; }
    public CalibrationPoint? VividCrystallisedLifeforce { get; init; }
    public CalibrationPoint? PrimalCrystallisedLifeforce { get; init; }
    public CalibrationPoint? SacredCrystallisedLifeforce { get; init; }
    public CalibrationPoint? FoulbornOrbOfAugmentation { get; init; }
    public CalibrationPoint? FoulbornRegalOrb { get; init; }
    public CalibrationPoint? FoulbornExaltedOrb { get; init; }
    public CalibrationPoint? FleshOfXesht { get; init; }
    public CalibrationPoint? CrystallisedRancour { get; init; }
    public CalibrationPoint? VolatileVaalOrb { get; init; }
    public CalibrationPoint? TaintedDivineTeardrop { get; init; }
    public CalibrationPoint? TaintedMythicOrb { get; init; }
    public CalibrationPoint? TaintedBlacksmithsWhetstone { get; init; }
    public CalibrationPoint? TaintedArmourersScrap { get; init; }
    public CalibrationPoint? TaintedExaltedOrb { get; init; }
    public CalibrationPoint? TaintedChaosOrb { get; init; }
    public CalibrationPoint? TaintedJewellersOrb { get; init; }
    public CalibrationPoint? TaintedChromaticOrb { get; init; }
    public CalibrationPoint? TaintedOrbOfFusing { get; init; }
    public CalibrationPoint? RefractingFog { get; init; }
    public CalibrationPoint? RoyalVisage { get; init; }
    public CalibrationPoint? TemperingOrb { get; init; }
    public CalibrationPoint? TailoringOrb { get; init; }
    public CalibrationPoint? SoulCoreOfInstability { get; init; }
    public CalibrationPoint? SoulCoreOfMight { get; init; }
    public CalibrationPoint? SoulCoreOfFinesse { get; init; }
    public CalibrationPoint? SoulCoreOfIntellect { get; init; }
    public CalibrationPoint? KaruiEnshroudingCrystal { get; init; }
    public CalibrationPoint? ImperialEnshroudingCrystal { get; init; }
    public CalibrationPoint? VaalEnshroudingCrystal { get; init; }
    public CalibrationPoint? TemplarEnshroudingCrystal { get; init; }
    public CalibrationPoint? MarakethEnshroudingCrystal { get; init; }
    public CalibrationPoint? AfarudEnshroudingCrystal { get; init; }
    public CalibrationPoint? AllflameEmberOfKulemak { get; init; }
    public CalibrationPoint? AllflameEmberOfResplendence { get; init; }
    public CalibrationPoint? AllflameEmberOfPropagation { get; init; }
    public CalibrationPoint? AllflameEmberOfFlesh { get; init; }
    public CalibrationPoint? AllflameEmberOfTheWildwood { get; init; }
    public CalibrationPoint? AllflameEmberOfTheEthereal { get; init; }
    public CalibrationPoint? AllflameEmberOfTheGilded { get; init; }
    public CalibrationPoint? AllflameEmberOfToads { get; init; }
    public CalibrationPoint? AllflameEmberOfTheCloister { get; init; }
    public CalibrationPoint? AllflameEmberOfTheMultitude { get; init; }
    public CalibrationPoint? AllflameEmberOfTheDivine { get; init; }
    public CalibrationPoint? SeasonButton { get; init; }

    public static CoordinateConfig FromOptions(CraftOptions options) => new()
    {
        SchemaVersion = 2,
        Units = "percent",
        InventoryOrigin = CalibrationPoint.From(options.InventoryOrigin),
        InventoryStep = CalibrationPoint.From(options.InventoryStep),
        ScrollFragment = CalibrationPoint.From(options.ScrollFragment),
        OrbOfAugmentation = CalibrationPoint.From(options.OrbOfAugmentation.IsValid ? options.OrbOfAugmentation : options.OrbofAugmentation),
        RegalOrb = CalibrationPoint.From(options.RegalOrb),
        FracturingOrb = CalibrationPoint.From(options.FracturingOrb),
        InstillingOrb = CalibrationPoint.From(options.InstillingOrb),
        EnkindlingOrb = CalibrationPoint.From(options.EnkindlingOrb),
        FracturingShard = CalibrationPoint.From(options.FracturingShard),
        AncientOrb = CalibrationPoint.From(options.AncientOrb),
        OrbOfChance = CalibrationPoint.From(options.OrbOfChance.IsValid ? options.OrbOfChance : options.OrbofChance),
        HinekorasLock = CalibrationPoint.From(options.HinekorasLock),
        MirrorOfKalandra = CalibrationPoint.From(options.MirrorOfKalandra.IsValid ? options.MirrorOfKalandra : options.MirrorofKalandra),
        DivineOrb = CalibrationPoint.From(options.DivineOrb),
        MirrorShard = CalibrationPoint.From(options.MirrorShard),
        ExaltedOrb = CalibrationPoint.From(options.ExaltedOrb),
        VeiledExaltedOrb = CalibrationPoint.From(options.VeiledExaltedOrb),
        VeiledChaosOrb = CalibrationPoint.From(options.VeiledChaosOrb),
        ScrollOfWisdom = CalibrationPoint.From(options.ScrollOfWisdom.IsValid ? options.ScrollOfWisdom : options.ScrollofWisdom),
        PortalScroll = CalibrationPoint.From(options.PortalScroll),
        OrbOfTransmutation = CalibrationPoint.From(options.OrbOfTransmutation.IsValid ? options.OrbOfTransmutation : options.OrbofTransmutation),
        OrbOfAlteration = CalibrationPoint.From(options.OrbOfAlteration.IsValid ? options.OrbOfAlteration : options.OrbofAlteration),
        TransmutationShard = CalibrationPoint.From(options.TransmutationShard),
        AlterationShard = CalibrationPoint.From(options.AlterationShard),
        OrbOfAnnulment = CalibrationPoint.From(options.OrbOfAnnulment.IsValid ? options.OrbOfAnnulment : options.OrbofAnnulment),
        BlacksmithsWhetstone = CalibrationPoint.From(options.BlacksmithsWhetstone),
        ArmourersScrap = CalibrationPoint.From(options.ArmourersScrap),
        GlassblowersBauble = CalibrationPoint.From(options.GlassblowersBauble),
        GemcuttersPrism = CalibrationPoint.From(options.GemcuttersPrism),
        OrbOfBinding = CalibrationPoint.From(options.OrbOfBinding.IsValid ? options.OrbOfBinding : options.OrbofBinding),
        ChaosOrb = CalibrationPoint.From(options.ChaosOrb),
        BlessedOrb = CalibrationPoint.From(options.BlessedOrb),
        SacredOrb = CalibrationPoint.From(options.SacredOrb),
        AlchemyShard = CalibrationPoint.From(options.AlchemyShard),
        JewellersOrb = CalibrationPoint.From(options.JewellersOrb),
        OrbOfFusing = CalibrationPoint.From(options.OrbOfFusing.IsValid ? options.OrbOfFusing : options.OrbofFusing),
        ChromaticOrb = CalibrationPoint.From(options.ChromaticOrb),
        OrbOfScouring = CalibrationPoint.From(options.OrbOfScouring.IsValid ? options.OrbOfScouring : options.OrbofScouring),
        OrbOfRegret = CalibrationPoint.From(options.OrbOfRegret.IsValid ? options.OrbOfRegret : options.OrbofRegret),
        OrbOfUnmaking = CalibrationPoint.From(options.OrbOfUnmaking.IsValid ? options.OrbOfUnmaking : options.OrbofUnmaking),
        StackedDeck = CalibrationPoint.From(options.StackedDeck),
        VaalOrb = CalibrationPoint.From(options.VaalOrb),
        ReflectingMist = CalibrationPoint.From(options.ReflectingMist),
        ItemSlot = CalibrationPoint.From(options.ItemSlot.IsValid ? options.ItemSlot : options.EquipSlot),
        CustomSolt0 = CalibrationPoint.From(options.CustomSolt0),
        CustomSolt1 = CalibrationPoint.From(options.CustomSolt1),
        CustomSolt2 = CalibrationPoint.From(options.CustomSolt2),
        CustomSolt3 = CalibrationPoint.From(options.CustomSolt3),
        CustomSolt4 = CalibrationPoint.From(options.CustomSolt4),
        CustomSolt5 = CalibrationPoint.From(options.CustomSolt5),
        CustomSolt6 = CalibrationPoint.From(options.CustomSolt6),
        CustomSolt7 = CalibrationPoint.From(options.CustomSolt7),
        CustomSolt8 = CalibrationPoint.From(options.CustomSolt8),
        CustomSolt9 = CalibrationPoint.From(options.CustomSolt9),
        CustomSolt10 = CalibrationPoint.From(options.CustomSolt10),
        CustomSolt11 = CalibrationPoint.From(options.CustomSolt11),
        CustomSolt12 = CalibrationPoint.From(options.CustomSolt12),
        CustomSolt13 = CalibrationPoint.From(options.CustomSolt13),
        DefaultButton = CalibrationPoint.From(options.DefaultButton.IsValid ? options.DefaultButton : options.DefaultUIButton),
        MemoryOfLoneliness = CalibrationPoint.From(options.MemoryOfLoneliness),
        MemoryOfTrauma = CalibrationPoint.From(options.MemoryOfTrauma),
        MemoryOfReverence = CalibrationPoint.From(options.MemoryOfReverence),
        OrbOfRemembrance = CalibrationPoint.From(options.OrbOfRemembrance),
        OrbOfIntention = CalibrationPoint.From(options.OrbOfIntention),
        OrbOfUnravelling = CalibrationPoint.From(options.OrbOfUnravelling),
        MavensChiselOfProcurement = CalibrationPoint.From(options.MavensChiselOfProcurement),
        MavensChiselOfProliferation = CalibrationPoint.From(options.MavensChiselOfProliferation),
        MavensChiselOfThreads = CalibrationPoint.From(options.MavensChiselOfThreads),
        MavensChiselOfDivination = CalibrationPoint.From(options.MavensChiselOfDivination),
        DivineVessel = CalibrationPoint.From(options.DivineVessel),
        MavensChiselOfAvarice = CalibrationPoint.From(options.MavensChiselOfAvarice),
        HuntersExaltedOrb = CalibrationPoint.From(options.HuntersExaltedOrb),
        CrusadersExaltedOrb = CalibrationPoint.From(options.CrusadersExaltedOrb),
        ShapersExaltedOrb = CalibrationPoint.From(options.ShapersExaltedOrb),
        RedeemersExaltedOrb = CalibrationPoint.From(options.RedeemersExaltedOrb),
        WarlordsExaltedOrb = CalibrationPoint.From(options.WarlordsExaltedOrb),
        EldersExaltedOrb = CalibrationPoint.From(options.EldersExaltedOrb),
        OrbOfDominance = CalibrationPoint.From(options.OrbOfDominance),
        AwakenersOrb = CalibrationPoint.From(options.AwakenersOrb),
        LightlessAstrolabe = CalibrationPoint.From(options.LightlessAstrolabe),
        GraspingAstrolabe = CalibrationPoint.From(options.GraspingAstrolabe),
        NamelessAstrolabe = CalibrationPoint.From(options.NamelessAstrolabe),
        FungalAstrolabe = CalibrationPoint.From(options.FungalAstrolabe),
        ChaoticAstrolabe = CalibrationPoint.From(options.ChaoticAstrolabe),
        TimelessAstrolabe = CalibrationPoint.From(options.TimelessAstrolabe),
        RunicAstrolabe = CalibrationPoint.From(options.RunicAstrolabe),
        ImmortalAstrolabe = CalibrationPoint.From(options.ImmortalAstrolabe),
        FeralAstrolabe = CalibrationPoint.From(options.FeralAstrolabe),
        RoyalAstrolabe = CalibrationPoint.From(options.RoyalAstrolabe),
        EldritchChaosOrb = CalibrationPoint.From(options.EldritchChaosOrb),
        EldritchExaltedOrb = CalibrationPoint.From(options.EldritchExaltedOrb),
        EldritchOrbOfAnnulment = CalibrationPoint.From(options.EldritchOrbOfAnnulment),
        OrbOfConflict = CalibrationPoint.From(options.OrbOfConflict),
        LesserEldritchEmber = CalibrationPoint.From(options.LesserEldritchEmber),
        GreaterEldritchEmber = CalibrationPoint.From(options.GreaterEldritchEmber),
        GrandEldritchEmber = CalibrationPoint.From(options.GrandEldritchEmber),
        ExceptionalEldritchEmber = CalibrationPoint.From(options.ExceptionalEldritchEmber),
        LesserEldritchIchor = CalibrationPoint.From(options.LesserEldritchIchor),
        GreaterEldritchIchor = CalibrationPoint.From(options.GreaterEldritchIchor),
        GrandEldritchIchor = CalibrationPoint.From(options.GrandEldritchIchor),
        ExceptionalEldritchIchor = CalibrationPoint.From(options.ExceptionalEldritchIchor),
        OtherworldlyButton = CalibrationPoint.From(options.OtherworldlyButton),
        WildCrystallisedLifeforce = CalibrationPoint.From(options.WildCrystallisedLifeforce),
        VividCrystallisedLifeforce = CalibrationPoint.From(options.VividCrystallisedLifeforce),
        PrimalCrystallisedLifeforce = CalibrationPoint.From(options.PrimalCrystallisedLifeforce),
        SacredCrystallisedLifeforce = CalibrationPoint.From(options.SacredCrystallisedLifeforce),
        FoulbornOrbOfAugmentation = CalibrationPoint.From(options.FoulbornOrbOfAugmentation),
        FoulbornRegalOrb = CalibrationPoint.From(options.FoulbornRegalOrb),
        FoulbornExaltedOrb = CalibrationPoint.From(options.FoulbornExaltedOrb),
        FleshOfXesht = CalibrationPoint.From(options.FleshOfXesht),
        CrystallisedRancour = CalibrationPoint.From(options.CrystallisedRancour),
        VolatileVaalOrb = CalibrationPoint.From(options.VolatileVaalOrb),
        TaintedDivineTeardrop = CalibrationPoint.From(options.TaintedDivineTeardrop),
        TaintedMythicOrb = CalibrationPoint.From(options.TaintedMythicOrb),
        TaintedBlacksmithsWhetstone = CalibrationPoint.From(options.TaintedBlacksmithsWhetstone),
        TaintedArmourersScrap = CalibrationPoint.From(options.TaintedArmourersScrap),
        TaintedExaltedOrb = CalibrationPoint.From(options.TaintedExaltedOrb),
        TaintedChaosOrb = CalibrationPoint.From(options.TaintedChaosOrb),
        TaintedJewellersOrb = CalibrationPoint.From(options.TaintedJewellersOrb),
        TaintedChromaticOrb = CalibrationPoint.From(options.TaintedChromaticOrb),
        TaintedOrbOfFusing = CalibrationPoint.From(options.TaintedOrbOfFusing),
        RefractingFog = CalibrationPoint.From(options.RefractingFog),
        RoyalVisage = CalibrationPoint.From(options.RoyalVisage),
        TemperingOrb = CalibrationPoint.From(options.TemperingOrb),
        TailoringOrb = CalibrationPoint.From(options.TailoringOrb),
        SoulCoreOfInstability = CalibrationPoint.From(options.SoulCoreOfInstability),
        SoulCoreOfMight = CalibrationPoint.From(options.SoulCoreOfMight),
        SoulCoreOfFinesse = CalibrationPoint.From(options.SoulCoreOfFinesse),
        SoulCoreOfIntellect = CalibrationPoint.From(options.SoulCoreOfIntellect),
        KaruiEnshroudingCrystal = CalibrationPoint.From(options.KaruiEnshroudingCrystal),
        ImperialEnshroudingCrystal = CalibrationPoint.From(options.ImperialEnshroudingCrystal),
        VaalEnshroudingCrystal = CalibrationPoint.From(options.VaalEnshroudingCrystal),
        TemplarEnshroudingCrystal = CalibrationPoint.From(options.TemplarEnshroudingCrystal),
        MarakethEnshroudingCrystal = CalibrationPoint.From(options.MarakethEnshroudingCrystal),
        AfarudEnshroudingCrystal = CalibrationPoint.From(options.AfarudEnshroudingCrystal),
        AllflameEmberOfKulemak = CalibrationPoint.From(options.AllflameEmberOfKulemak),
        AllflameEmberOfResplendence = CalibrationPoint.From(options.AllflameEmberOfResplendence),
        AllflameEmberOfPropagation = CalibrationPoint.From(options.AllflameEmberOfPropagation),
        AllflameEmberOfFlesh = CalibrationPoint.From(options.AllflameEmberOfFlesh),
        AllflameEmberOfTheWildwood = CalibrationPoint.From(options.AllflameEmberOfTheWildwood),
        AllflameEmberOfTheEthereal = CalibrationPoint.From(options.AllflameEmberOfTheEthereal),
        AllflameEmberOfTheGilded = CalibrationPoint.From(options.AllflameEmberOfTheGilded),
        AllflameEmberOfToads = CalibrationPoint.From(options.AllflameEmberOfToads),
        AllflameEmberOfTheCloister = CalibrationPoint.From(options.AllflameEmberOfTheCloister),
        AllflameEmberOfTheMultitude = CalibrationPoint.From(options.AllflameEmberOfTheMultitude),
        AllflameEmberOfTheDivine = CalibrationPoint.From(options.AllflameEmberOfTheDivine),
        SeasonButton = CalibrationPoint.From(options.SeasonButton.IsValid ? options.SeasonButton : options.SeasonUIButton),
    };

    public CraftOptions ApplyTo(CraftOptions options)
    {
        Validate();
        return options with
        {
            InventoryOrigin = InventoryOrigin?.ToRelative() ?? options.InventoryOrigin,
            InventoryStep = InventoryStep?.ToRelative() ?? options.InventoryStep,
            ScrollFragment = ScrollFragment?.ToRelative() ?? options.ScrollFragment,
            OrbOfAugmentation = OrbOfAugmentation?.ToRelative() ?? options.OrbOfAugmentation,
            RegalOrb = RegalOrb?.ToRelative() ?? options.RegalOrb,
            FracturingOrb = FracturingOrb?.ToRelative() ?? options.FracturingOrb,
            InstillingOrb = InstillingOrb?.ToRelative() ?? options.InstillingOrb,
            EnkindlingOrb = EnkindlingOrb?.ToRelative() ?? options.EnkindlingOrb,
            FracturingShard = FracturingShard?.ToRelative() ?? options.FracturingShard,
            AncientOrb = AncientOrb?.ToRelative() ?? options.AncientOrb,
            OrbOfChance = OrbOfChance?.ToRelative() ?? options.OrbOfChance,
            HinekorasLock = HinekorasLock?.ToRelative() ?? options.HinekorasLock,
            MirrorOfKalandra = MirrorOfKalandra?.ToRelative() ?? options.MirrorOfKalandra,
            DivineOrb = DivineOrb?.ToRelative() ?? options.DivineOrb,
            MirrorShard = MirrorShard?.ToRelative() ?? options.MirrorShard,
            ExaltedOrb = ExaltedOrb?.ToRelative() ?? options.ExaltedOrb,
            VeiledExaltedOrb = VeiledExaltedOrb?.ToRelative() ?? options.VeiledExaltedOrb,
            VeiledChaosOrb = VeiledChaosOrb?.ToRelative() ?? options.VeiledChaosOrb,
            ScrollOfWisdom = ScrollOfWisdom?.ToRelative() ?? options.ScrollOfWisdom,
            PortalScroll = PortalScroll?.ToRelative() ?? options.PortalScroll,
            OrbOfTransmutation = OrbOfTransmutation?.ToRelative() ?? options.OrbOfTransmutation,
            OrbOfAlteration = OrbOfAlteration?.ToRelative() ?? options.OrbOfAlteration,
            TransmutationShard = TransmutationShard?.ToRelative() ?? options.TransmutationShard,
            AlterationShard = AlterationShard?.ToRelative() ?? options.AlterationShard,
            OrbOfAnnulment = OrbOfAnnulment?.ToRelative() ?? options.OrbOfAnnulment,
            BlacksmithsWhetstone = BlacksmithsWhetstone?.ToRelative() ?? options.BlacksmithsWhetstone,
            ArmourersScrap = ArmourersScrap?.ToRelative() ?? options.ArmourersScrap,
            GlassblowersBauble = GlassblowersBauble?.ToRelative() ?? options.GlassblowersBauble,
            GemcuttersPrism = GemcuttersPrism?.ToRelative() ?? options.GemcuttersPrism,
            OrbOfBinding = OrbOfBinding?.ToRelative() ?? options.OrbOfBinding,
            ChaosOrb = ChaosOrb?.ToRelative() ?? options.ChaosOrb,
            BlessedOrb = BlessedOrb?.ToRelative() ?? options.BlessedOrb,
            SacredOrb = SacredOrb?.ToRelative() ?? options.SacredOrb,
            AlchemyShard = AlchemyShard?.ToRelative() ?? options.AlchemyShard,
            JewellersOrb = JewellersOrb?.ToRelative() ?? options.JewellersOrb,
            OrbOfFusing = OrbOfFusing?.ToRelative() ?? options.OrbOfFusing,
            ChromaticOrb = ChromaticOrb?.ToRelative() ?? options.ChromaticOrb,
            OrbOfScouring = OrbOfScouring?.ToRelative() ?? options.OrbOfScouring,
            OrbOfRegret = OrbOfRegret?.ToRelative() ?? options.OrbOfRegret,
            OrbOfUnmaking = OrbOfUnmaking?.ToRelative() ?? options.OrbOfUnmaking,
            StackedDeck = StackedDeck?.ToRelative() ?? options.StackedDeck,
            VaalOrb = VaalOrb?.ToRelative() ?? options.VaalOrb,
            ReflectingMist = ReflectingMist?.ToRelative() ?? options.ReflectingMist,
            ItemSlot = ItemSlot?.ToRelative() ?? options.ItemSlot,
            CustomSolt0 = CustomSolt0?.ToRelative() ?? options.CustomSolt0,
            CustomSolt1 = CustomSolt1?.ToRelative() ?? options.CustomSolt1,
            CustomSolt2 = CustomSolt2?.ToRelative() ?? options.CustomSolt2,
            CustomSolt3 = CustomSolt3?.ToRelative() ?? options.CustomSolt3,
            CustomSolt4 = CustomSolt4?.ToRelative() ?? options.CustomSolt4,
            CustomSolt5 = CustomSolt5?.ToRelative() ?? options.CustomSolt5,
            CustomSolt6 = CustomSolt6?.ToRelative() ?? options.CustomSolt6,
            CustomSolt7 = CustomSolt7?.ToRelative() ?? options.CustomSolt7,
            CustomSolt8 = CustomSolt8?.ToRelative() ?? options.CustomSolt8,
            CustomSolt9 = CustomSolt9?.ToRelative() ?? options.CustomSolt9,
            CustomSolt10 = CustomSolt10?.ToRelative() ?? options.CustomSolt10,
            CustomSolt11 = CustomSolt11?.ToRelative() ?? options.CustomSolt11,
            CustomSolt12 = CustomSolt12?.ToRelative() ?? options.CustomSolt12,
            CustomSolt13 = CustomSolt13?.ToRelative() ?? options.CustomSolt13,
            DefaultButton = DefaultButton?.ToRelative() ?? options.DefaultButton,
            MemoryOfLoneliness = MemoryOfLoneliness?.ToRelative() ?? options.MemoryOfLoneliness,
            MemoryOfTrauma = MemoryOfTrauma?.ToRelative() ?? options.MemoryOfTrauma,
            MemoryOfReverence = MemoryOfReverence?.ToRelative() ?? options.MemoryOfReverence,
            OrbOfRemembrance = OrbOfRemembrance?.ToRelative() ?? options.OrbOfRemembrance,
            OrbOfIntention = OrbOfIntention?.ToRelative() ?? options.OrbOfIntention,
            OrbOfUnravelling = OrbOfUnravelling?.ToRelative() ?? options.OrbOfUnravelling,
            MavensChiselOfProcurement = MavensChiselOfProcurement?.ToRelative() ?? options.MavensChiselOfProcurement,
            MavensChiselOfProliferation = MavensChiselOfProliferation?.ToRelative() ?? options.MavensChiselOfProliferation,
            MavensChiselOfThreads = MavensChiselOfThreads?.ToRelative() ?? options.MavensChiselOfThreads,
            MavensChiselOfDivination = MavensChiselOfDivination?.ToRelative() ?? options.MavensChiselOfDivination,
            DivineVessel = DivineVessel?.ToRelative() ?? options.DivineVessel,
            MavensChiselOfAvarice = MavensChiselOfAvarice?.ToRelative() ?? options.MavensChiselOfAvarice,
            HuntersExaltedOrb = HuntersExaltedOrb?.ToRelative() ?? options.HuntersExaltedOrb,
            CrusadersExaltedOrb = CrusadersExaltedOrb?.ToRelative() ?? options.CrusadersExaltedOrb,
            ShapersExaltedOrb = ShapersExaltedOrb?.ToRelative() ?? options.ShapersExaltedOrb,
            RedeemersExaltedOrb = RedeemersExaltedOrb?.ToRelative() ?? options.RedeemersExaltedOrb,
            WarlordsExaltedOrb = WarlordsExaltedOrb?.ToRelative() ?? options.WarlordsExaltedOrb,
            EldersExaltedOrb = EldersExaltedOrb?.ToRelative() ?? options.EldersExaltedOrb,
            OrbOfDominance = OrbOfDominance?.ToRelative() ?? options.OrbOfDominance,
            AwakenersOrb = AwakenersOrb?.ToRelative() ?? options.AwakenersOrb,
            LightlessAstrolabe = LightlessAstrolabe?.ToRelative() ?? options.LightlessAstrolabe,
            GraspingAstrolabe = GraspingAstrolabe?.ToRelative() ?? options.GraspingAstrolabe,
            NamelessAstrolabe = NamelessAstrolabe?.ToRelative() ?? options.NamelessAstrolabe,
            FungalAstrolabe = FungalAstrolabe?.ToRelative() ?? options.FungalAstrolabe,
            ChaoticAstrolabe = ChaoticAstrolabe?.ToRelative() ?? options.ChaoticAstrolabe,
            TimelessAstrolabe = TimelessAstrolabe?.ToRelative() ?? options.TimelessAstrolabe,
            RunicAstrolabe = RunicAstrolabe?.ToRelative() ?? options.RunicAstrolabe,
            ImmortalAstrolabe = ImmortalAstrolabe?.ToRelative() ?? options.ImmortalAstrolabe,
            FeralAstrolabe = FeralAstrolabe?.ToRelative() ?? options.FeralAstrolabe,
            RoyalAstrolabe = RoyalAstrolabe?.ToRelative() ?? options.RoyalAstrolabe,
            EldritchChaosOrb = EldritchChaosOrb?.ToRelative() ?? options.EldritchChaosOrb,
            EldritchExaltedOrb = EldritchExaltedOrb?.ToRelative() ?? options.EldritchExaltedOrb,
            EldritchOrbOfAnnulment = EldritchOrbOfAnnulment?.ToRelative() ?? options.EldritchOrbOfAnnulment,
            OrbOfConflict = OrbOfConflict?.ToRelative() ?? options.OrbOfConflict,
            LesserEldritchEmber = LesserEldritchEmber?.ToRelative() ?? options.LesserEldritchEmber,
            GreaterEldritchEmber = GreaterEldritchEmber?.ToRelative() ?? options.GreaterEldritchEmber,
            GrandEldritchEmber = GrandEldritchEmber?.ToRelative() ?? options.GrandEldritchEmber,
            ExceptionalEldritchEmber = ExceptionalEldritchEmber?.ToRelative() ?? options.ExceptionalEldritchEmber,
            LesserEldritchIchor = LesserEldritchIchor?.ToRelative() ?? options.LesserEldritchIchor,
            GreaterEldritchIchor = GreaterEldritchIchor?.ToRelative() ?? options.GreaterEldritchIchor,
            GrandEldritchIchor = GrandEldritchIchor?.ToRelative() ?? options.GrandEldritchIchor,
            ExceptionalEldritchIchor = ExceptionalEldritchIchor?.ToRelative() ?? options.ExceptionalEldritchIchor,
            OtherworldlyButton = OtherworldlyButton?.ToRelative() ?? options.OtherworldlyButton,
            WildCrystallisedLifeforce = WildCrystallisedLifeforce?.ToRelative() ?? options.WildCrystallisedLifeforce,
            VividCrystallisedLifeforce = VividCrystallisedLifeforce?.ToRelative() ?? options.VividCrystallisedLifeforce,
            PrimalCrystallisedLifeforce = PrimalCrystallisedLifeforce?.ToRelative() ?? options.PrimalCrystallisedLifeforce,
            SacredCrystallisedLifeforce = SacredCrystallisedLifeforce?.ToRelative() ?? options.SacredCrystallisedLifeforce,
            FoulbornOrbOfAugmentation = FoulbornOrbOfAugmentation?.ToRelative() ?? options.FoulbornOrbOfAugmentation,
            FoulbornRegalOrb = FoulbornRegalOrb?.ToRelative() ?? options.FoulbornRegalOrb,
            FoulbornExaltedOrb = FoulbornExaltedOrb?.ToRelative() ?? options.FoulbornExaltedOrb,
            FleshOfXesht = FleshOfXesht?.ToRelative() ?? options.FleshOfXesht,
            CrystallisedRancour = CrystallisedRancour?.ToRelative() ?? options.CrystallisedRancour,
            VolatileVaalOrb = VolatileVaalOrb?.ToRelative() ?? options.VolatileVaalOrb,
            TaintedDivineTeardrop = TaintedDivineTeardrop?.ToRelative() ?? options.TaintedDivineTeardrop,
            TaintedMythicOrb = TaintedMythicOrb?.ToRelative() ?? options.TaintedMythicOrb,
            TaintedBlacksmithsWhetstone = TaintedBlacksmithsWhetstone?.ToRelative() ?? options.TaintedBlacksmithsWhetstone,
            TaintedArmourersScrap = TaintedArmourersScrap?.ToRelative() ?? options.TaintedArmourersScrap,
            TaintedExaltedOrb = TaintedExaltedOrb?.ToRelative() ?? options.TaintedExaltedOrb,
            TaintedChaosOrb = TaintedChaosOrb?.ToRelative() ?? options.TaintedChaosOrb,
            TaintedJewellersOrb = TaintedJewellersOrb?.ToRelative() ?? options.TaintedJewellersOrb,
            TaintedChromaticOrb = TaintedChromaticOrb?.ToRelative() ?? options.TaintedChromaticOrb,
            TaintedOrbOfFusing = TaintedOrbOfFusing?.ToRelative() ?? options.TaintedOrbOfFusing,
            RefractingFog = RefractingFog?.ToRelative() ?? options.RefractingFog,
            RoyalVisage = RoyalVisage?.ToRelative() ?? options.RoyalVisage,
            TemperingOrb = TemperingOrb?.ToRelative() ?? options.TemperingOrb,
            TailoringOrb = TailoringOrb?.ToRelative() ?? options.TailoringOrb,
            SoulCoreOfInstability = SoulCoreOfInstability?.ToRelative() ?? options.SoulCoreOfInstability,
            SoulCoreOfMight = SoulCoreOfMight?.ToRelative() ?? options.SoulCoreOfMight,
            SoulCoreOfFinesse = SoulCoreOfFinesse?.ToRelative() ?? options.SoulCoreOfFinesse,
            SoulCoreOfIntellect = SoulCoreOfIntellect?.ToRelative() ?? options.SoulCoreOfIntellect,
            KaruiEnshroudingCrystal = KaruiEnshroudingCrystal?.ToRelative() ?? options.KaruiEnshroudingCrystal,
            ImperialEnshroudingCrystal = ImperialEnshroudingCrystal?.ToRelative() ?? options.ImperialEnshroudingCrystal,
            VaalEnshroudingCrystal = VaalEnshroudingCrystal?.ToRelative() ?? options.VaalEnshroudingCrystal,
            TemplarEnshroudingCrystal = TemplarEnshroudingCrystal?.ToRelative() ?? options.TemplarEnshroudingCrystal,
            MarakethEnshroudingCrystal = MarakethEnshroudingCrystal?.ToRelative() ?? options.MarakethEnshroudingCrystal,
            AfarudEnshroudingCrystal = AfarudEnshroudingCrystal?.ToRelative() ?? options.AfarudEnshroudingCrystal,
            AllflameEmberOfKulemak = AllflameEmberOfKulemak?.ToRelative() ?? options.AllflameEmberOfKulemak,
            AllflameEmberOfResplendence = AllflameEmberOfResplendence?.ToRelative() ?? options.AllflameEmberOfResplendence,
            AllflameEmberOfPropagation = AllflameEmberOfPropagation?.ToRelative() ?? options.AllflameEmberOfPropagation,
            AllflameEmberOfFlesh = AllflameEmberOfFlesh?.ToRelative() ?? options.AllflameEmberOfFlesh,
            AllflameEmberOfTheWildwood = AllflameEmberOfTheWildwood?.ToRelative() ?? options.AllflameEmberOfTheWildwood,
            AllflameEmberOfTheEthereal = AllflameEmberOfTheEthereal?.ToRelative() ?? options.AllflameEmberOfTheEthereal,
            AllflameEmberOfTheGilded = AllflameEmberOfTheGilded?.ToRelative() ?? options.AllflameEmberOfTheGilded,
            AllflameEmberOfToads = AllflameEmberOfToads?.ToRelative() ?? options.AllflameEmberOfToads,
            AllflameEmberOfTheCloister = AllflameEmberOfTheCloister?.ToRelative() ?? options.AllflameEmberOfTheCloister,
            AllflameEmberOfTheMultitude = AllflameEmberOfTheMultitude?.ToRelative() ?? options.AllflameEmberOfTheMultitude,
            AllflameEmberOfTheDivine = AllflameEmberOfTheDivine?.ToRelative() ?? options.AllflameEmberOfTheDivine,
            SeasonButton = SeasonButton?.ToRelative() ?? options.SeasonButton,
            OrbofAlteration = OrbOfAlteration?.ToRelative() ?? options.OrbofAlteration,
            OrbofFusing = OrbOfFusing?.ToRelative() ?? options.OrbofFusing,
            SeasonUIButton = SeasonButton?.ToRelative() ?? options.SeasonUIButton,
            OrbofRegret = OrbOfRegret?.ToRelative() ?? options.OrbofRegret,
            OrbofScouring = OrbOfScouring?.ToRelative() ?? options.OrbofScouring,
            OrbofAnnulment = OrbOfAnnulment?.ToRelative() ?? options.OrbofAnnulment,
            EquipSlot = ItemSlot?.ToRelative() ?? options.EquipSlot,
            OrbofAugmentation = OrbOfAugmentation?.ToRelative() ?? options.OrbofAugmentation,
            MirrorofKalandra = MirrorOfKalandra?.ToRelative() ?? options.MirrorofKalandra,
            OrbofBinding = OrbOfBinding?.ToRelative() ?? options.OrbofBinding,
            ScrollofWisdom = ScrollOfWisdom?.ToRelative() ?? options.ScrollofWisdom,
            OrbofUnmaking = OrbOfUnmaking?.ToRelative() ?? options.OrbofUnmaking,
            OrbofChance = OrbOfChance?.ToRelative() ?? options.OrbofChance,
            OrbofTransmutation = OrbOfTransmutation?.ToRelative() ?? options.OrbofTransmutation,
            DefaultUIButton = DefaultButton?.ToRelative() ?? options.DefaultUIButton,
        };
    }
    public void Validate()
    {
        if (SchemaVersion is not (1 or 2)) throw new ArgumentException($"不支持的坐标配置版本：{SchemaVersion}，当前支持 1、2。");
        if (Units != "percent") throw new ArgumentException("坐标配置 units 必须为 percent（百分比）。");
        var points = GetType().GetProperties()
            .Where(property => property.PropertyType == typeof(CalibrationPoint))
            .Select(property => property.GetValue(this) as CalibrationPoint);
        if (points.Any(point => point != null && !point.ToRelative().IsValid))
            throw new ArgumentException("坐标 x、y 必须是大于 0 且小于 100 的有限数字。");
        if (InventoryOrigin == null || InventoryStep == null)
            throw new ArgumentException("背包原点和步长不能为空。");
        var lastSlot = new RelativePoint(InventoryOrigin.X / 100 + 11 * InventoryStep.X / 100,
            InventoryOrigin.Y / 100 + 4 * InventoryStep.Y / 100);
        if (!lastSlot.IsValid) throw new ArgumentException("背包起点和步长使背包格子超出游戏客户区。");
    }
}

public static class CoordinateConfigFile
{
    public static string DefaultPath => ConfigurationManager.CoordinatesPath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new TwoDecimalFloatConverter() }
    };

    public static CoordinateConfig Load(string path)
    {
        var config = JsonSerializer.Deserialize<CoordinateConfig>(File.ReadAllText(path), JsonOptions)
            ?? throw new JsonException("坐标配置不能为空。");
        config.Validate();
        return config;
    }

    public static void Save(string path, CoordinateConfig config)
    {
        config.Validate();
        string fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        string temporary = fullPath + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(config, JsonOptions));
        File.Move(temporary, fullPath, true);
    }
}

// Keep percentage coordinates numeric while writing exactly two decimal places.
internal sealed class TwoDecimalFloatConverter : System.Text.Json.Serialization.JsonConverter<float>
{
    public override float Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.GetSingle();

    public override void Write(Utf8JsonWriter writer, float value, JsonSerializerOptions options)
        => writer.WriteRawValue(value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
}
