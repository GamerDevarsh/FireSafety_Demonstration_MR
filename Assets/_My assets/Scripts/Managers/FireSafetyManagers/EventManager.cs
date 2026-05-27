using System;

public static class EventManager
{
    public static event Action<IFire> OnFireExtinguished;
    public static event Action OnIncorrectExtinguisher;
    public static event Action OnPinRemoved;
    public static event Action OnHoseGrabbed;

    public static void NotifyFireExtinguished(IFire fire) => OnFireExtinguished?.Invoke(fire);
    public static void NotifyIncorrectExtinguisher() => OnIncorrectExtinguisher?.Invoke();
    public static void NotifyPinRemoved() => OnPinRemoved?.Invoke();
    public static void NotifyHoseGrabbed() => OnHoseGrabbed?.Invoke();
}



#region Old Code
//using UnityEngine;
//using System;

//public class EventManager : MonoBehaviour
//{
//    public static event Action<IFire> OnFireExtinguished;
//    public static event Action OnIncorrectExtinguisher;
//    public static event Action OnPinRemoved;
//    public static event Action OnHoseGrabbed;

//    public static void NotifyFireExtinguished(IFire fire) => OnFireExtinguished?.Invoke(fire);
//    public static void NotifyIncorrectExtinguisher() => OnIncorrectExtinguisher?.Invoke();

//    //public static void NotifyPinRemoved() => OnPinRemoved?.Invoke();
//    //public static void NotifyHoseGrabbed() => OnHoseGrabbed?.Invoke();
//}
#endregion