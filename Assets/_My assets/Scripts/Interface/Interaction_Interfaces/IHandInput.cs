using UnityEngine;
// Interface for hand input
public interface IHandInput
{
    bool IsGrabbing();
    bool IsThrowing();
    Vector3 GetVelocity();
    event System.Action OnStartThrowing;
    event System.Action OnStopThrowing;
    event System.Action OnStartGrabbing;
    event System.Action OnStopGrabbing;
}

//public interface IHandInput
//{
//    bool IsGrabbing();
//    bool IsThrowing();
//    Vector3 GetVelocity();
//}
