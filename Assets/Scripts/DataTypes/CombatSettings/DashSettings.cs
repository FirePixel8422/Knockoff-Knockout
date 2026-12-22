using Fire_Pixel.Utility;

[System.Serializable]
public struct DashSettings
{
    public int Duration;

    public int Startup;
    public int Recovery;

    public SampledAnimationCurve Curve;
    public float BackDashPower;
    public float ForwardDashPower;
}