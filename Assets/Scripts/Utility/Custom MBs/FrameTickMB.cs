using UnityEngine;
using Fire_Pixel.Utility;

public class FrameTickMB : MonoBehaviour
{
    protected virtual void OnEnable()
    {
        CallbackManager.RegisterCallback(OnTickUpdate, CallbackType.TickUpdate);
    }
    protected virtual void OnDisable()
    {
        CallbackManager.UnRegisterCallback(OnTickUpdate, CallbackType.TickUpdate);
    }

    /// <summary>Called every game tick, caught up if the game is running behind.</summary>
    protected virtual void OnTickUpdate() { }
}