using Fire_Pixel.Utility;

/// <summary>
/// Static class containing game rules loaded from SO data.
/// </summary>
public static class GameRules
{
    public static StickyAction PostRulesInitialized { get; set; } = new StickyAction();
    public static CombatSettings CombatSettings { get; private set; }
    public static AnimHashes AnimHashes { get; private set; }


    public static void Reset()
    {
        PostRulesInitialized = new StickyAction();
    }
    public static void SetGameRules(CombatSettings combatSettings, AnimHashes animHashes)
    {
        CombatSettings = combatSettings;
        AnimHashes = animHashes;

        CallbackManager.RegisterCallback(Reset, CallbackType.ApplicationQuit);
        PostRulesInitialized?.Invoke();
    }
}