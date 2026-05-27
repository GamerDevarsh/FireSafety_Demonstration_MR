public enum FireType
{
    OfficeFire, // CO2
    ElectricalFire,
    KitchenFire,
    ChemicalFire,
    WarehouseFire,     // Water
    MixedLabFire,     // Foam
    FuelStationFire     // Dry Powder
}

public enum ExtinguisherType
{
    CO2 = 0,
    Water = 1,
    Foam = 2,
    DryPowder = 3
}

public enum ScenarioState
{
    Welcome,
    Overview,
    Scenario1,  // CO2
    Scenario2,  // Water
    Scenario3,  // Foam
    Scenario4,  // Dry Powder
    QuizWelcomeCanvas,
    Quiz1,
    Quiz2,
    Quiz3,
    Quiz4,
    Scoreboard
}

public enum SnapAxis
{
    None = 0,
    X = 1,
    Y = 2,
    Z = 4
}

public enum PopupName
{
    None,
    Loading,
    CompletionPopup
}

public enum ScreenName
{
    None,
    WelComeScreen,
    ExtinguisherOverview,
    ScenarioCanvas,
    QuizWelcomeCanvas,
    QuizCanvas1,  // Add for Quiz 1
    QuizCanvas2,  // Add for Quiz 2
    QuizCanvas3,  // Add for Quiz 3
    QuizCanvas4,  // Add for Quiz 4
    ScoreboardCanvas,
    WhenToUseCanvas,
    PullPinCanvas,
    GrabTriggerCanvas,
    GrabHoseCanvas
}





#region "OLD CODE"
//public class Constants
//{
//    public enum FireType
//    {
//        OfficeFire,
//        KitchenFire,
//        WarehousePaperWoodFire,
//        FuelStationFire,
//        MixedLabFire,
//        DeepFryerFire,
//        LaptopFire,
//        PaintCansPaperFire,
//        BinPaperWoodFire,
//        GasPumpFire
//    }

//    public enum ExtinguisherType
//    {
//        CO2,
//        WetChemical,
//        WaterOrFoam,
//        DryPowder,
//        Foam
//    }

//    public enum ScenarioState
//    {
//        Welcome,
//        Overview,
//        Scenario1,
//        Scenario2,
//        Scenario3,
//        Scenario4,
//        Scenario5,
//        Quiz1,
//        Quiz2,
//        Quiz3,
//        Quiz4,
//        Quiz5,
//        Scoreboard
//    }

//    public enum SnapAxis
//    {
//        None = 0,
//        X = 1,
//        Y = 2,
//        Z = 4
//    }
//}
#endregion