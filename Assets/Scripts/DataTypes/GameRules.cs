using Fire_Pixel.Utility;

/// <summary>
/// Static class containing game rules loaded from SO data.
/// </summary>
public static class GameRules
{
    public static CombatSettings CombatSettings { get; private set; }
    public static StickyAction PostRulesInitialized { get; set; } = new StickyAction();


    public static void Reset()
    {
        PostRulesInitialized = new StickyAction();
    }
    public static void SetGameRules(CombatSettings combatSettings)
    {
        CombatSettings = combatSettings;
        PostRulesInitialized?.Invoke();

        CallbackManager.RegisterCallback(Reset, CallbackType.ApplicationQuit);
    }
}