using UnityEngine;
using Fire_Pixel.Utility;

public class FrameTickUpdateMB : MonoBehaviour
{
    protected virtual void OnEnable()
    {
        CallbackManager.RegisterCallback(OnUpdate, CallbackType.Update);
        CallbackManager.RegisterCallback(OnTickUpdate, CallbackType.TickUpdate);
    }
    protected virtual void OnDisable()
    {
        CallbackManager.UnRegisterCallback(OnUpdate, CallbackType.Update);
        CallbackManager.UnRegisterCallback(OnTickUpdate, CallbackType.TickUpdate);
    }

    /// <summary>Called every frame.</summary>
    protected virtual void OnUpdate() { }

    /// <summary>Called every game tick, caught up if the game is running behind.</summary>
    protected virtual void OnTickUpdate() { }
}