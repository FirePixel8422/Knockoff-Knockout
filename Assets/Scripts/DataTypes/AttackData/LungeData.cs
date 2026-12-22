using Fire_Pixel.Utility;
using Unity.Mathematics;

[System.Serializable]
[InspectorButtonCompatibility]
public struct LungeData
{
    public SampledAnimationCurve Curve;
    public int2 Window;
    public float TotalLunge;
}