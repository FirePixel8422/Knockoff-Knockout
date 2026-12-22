using Fire_Pixel.Utility;
using TMPro;
using UnityEngine;


public class MatchStartAnimator : MonoBehaviour
{
    public static MatchStartAnimator Instance { get; private set; }
    private void Awake() => Instance = this;


    [SerializeField] private TextMeshProUGUI matchTimerText;
    [SerializeField] private Transform scalingTransform;

    [SerializeField] private float growScale = 5;
    [SerializeField] private float countDownSpeed = 1;
    [SerializeField] private float startDelay = 0.5f;
    [SerializeField] private float endDelay = 0.5f;

    [SerializeField, InspectorReadOnly] private float cTimer;

    public const int TIMER_START = 3;



    [InspectorButton]
    public void StartTimer()
    {
        this.Schedule(Internal_StartTimer, startDelay);
    }
    private void Internal_StartTimer()
    {
        cTimer = Time.time + (float)(TIMER_START / countDownSpeed);
        CallbackManager.RegisterCallback(UpdateTimer, CallbackType.Update);
    }

    private void UpdateTimer()
    {
        float timeLeft = cTimer - Time.time;
        float timeLeftCeil = Mathf.Ceil(timeLeft * countDownSpeed);

        matchTimerText.text = timeLeftCeil.ToString();

        float t = timeLeftCeil - (timeLeft * countDownSpeed);
        float scale = Mathf.Lerp(1, growScale, t);

        scalingTransform.localScale = Vector3.one * scale;

        if (timeLeft <= 0)
        {
            matchTimerText.text = "FIGHT";
            CallbackManager.UnRegisterCallback(UpdateTimer, CallbackType.Update);

            this.Schedule(ResetTimerText, endDelay);
        }
    }
    private void ResetTimerText()
    {
        matchTimerText.text = "";
    }
}
