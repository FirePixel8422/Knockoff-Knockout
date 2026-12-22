using Fire_Pixel.Utility;

[System.Serializable]
public struct SideStepSettings
{
    public int Duration;
    public int Startup;
    public int Recovery;

    public SampledAnimationCurve DurationCurve;

    public float SideStepPower;
    public float ForwardPower;

    public FloatRange DistanceRange;
    public float MaxDistancePowerMultiplier;
}