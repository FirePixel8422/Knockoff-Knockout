
/// <summary>
/// Static class that holds constant project configuration.
/// </summary>
public static class GlobalGameData
{
    public const string SDS_DEBUG_ONLY = "ENABLE_DEBUG_SYSTEMS";
    public const string SDS_EDITOR_ONLY = "UNITY_EDITOR";

    public const int MAX_PLAYERS = 2;
    public const bool LOG_FILE_OPERATIONS = false;

    public const float TICK_TIME = 1f / 60;
    public const int MAX_TICK_CATCH_UP = 5;

    public const int INPUT_BUFFER_SIZE = 20;
    public const int ATTACK_BUFFER_SIZE = 10;

    public const int DIRECTION_BUFFER_WINDOW = 1;
    public const int MAX_DOUBLE_TAP_TICKS = 16;
}