#if UNITY_EDITOR
using Fire_Pixel.Utility;

[System.Serializable]
public struct AdvantageInfoContainer
{
    [InspectorReadOnly] public string AttackDuration;
    [InspectorReadOnly] public string OnHit;
    [InspectorReadOnly] public string OnBlock;
    [InspectorReadOnly] public string OnCounter;
    [InspectorReadOnly] public string OnWhiff;
}
#endif