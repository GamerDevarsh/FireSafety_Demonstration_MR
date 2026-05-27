using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SandThrowManager : MonoBehaviour
{
    public static SandThrowManager Instance { get; private set; }

    [System.Serializable]
    public class HandData
    {
        public OVRInput.Controller controller;
        public ParticleSystem particleSystem;
    }

    [SerializeField] private List<HandData> hands = new List<HandData>();
    private List<HandState> handStates = new List<HandState>();
    private HandState currentHandState;
    private Dictionary<HandState, Coroutine> activeCoroutines = new Dictionary<HandState, Coroutine>();

    [SerializeField] private float particleEffectStopDelay = 0.5f;

    private class HandState
    {
        public IHandInput handInput;
        public ParticleSystem particleSystem;
        public bool hasSand;
        public bool isThrowing;
        public bool isGrabbing;
        public bool hasThrown;
        public InputTrackingManager.InputType lastGrabbingInput; // Track the input type that triggered the grab
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        //else
        //{
        //    Destroy(gameObject);
        //}
    }

    void Start()
    {
        foreach (var handData in hands)
        {
            IHandInput input = InputTrackingManager.Instance.GetHandInput(handData.controller);
            if (input == null)
            {
                Debug.LogError($"No IHandInput found for controller: {handData.controller}");
                continue;
            }

            ParticleSystem ps = handData.particleSystem;
            if (ps == null)
            {
                Debug.LogError($"No ParticleSystem assigned for controller: {handData.controller}");
                continue;
            }

            var state = new HandState
            {
                handInput = input,
                particleSystem = ps,
                hasSand = false,
                isThrowing = false,
                isGrabbing = false,
                hasThrown = false,
                lastGrabbingInput = InputTrackingManager.InputType.None
            };
            handStates.Add(state);

            Debug.Log($"Subscribed to events for {handData.controller}");
            input.OnStartThrowing += () => StartThrowing(state);
            input.OnStopThrowing += () => StopThrowing(state);
            input.OnStartGrabbing += () => StartGrabbing(state);
            input.OnStopGrabbing += () => StopGrabbing(state);
        }
    }

    void OnDestroy()
    {
        foreach (var state in handStates)
        {
            state.handInput.OnStartThrowing -= () => StartThrowing(state);
            state.handInput.OnStopThrowing -= () => StopThrowing(state);
            state.handInput.OnStartGrabbing -= () => StartGrabbing(state);
            state.handInput.OnStopGrabbing -= () => StopGrabbing(state);
        }
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void StartThrowing(HandState state)
    {
        Debug.Log($"StartThrowing initiated for {state.handInput}");
        if (activeCoroutines.ContainsKey(state) && activeCoroutines[state] != null)
        {
            Debug.LogError($"StartThrowing already in progress for {state.handInput}. Stopping previous coroutine.");
            return;
        }
        activeCoroutines[state] = StartCoroutine(ThrowParticleEffect(state));
    }

    IEnumerator ThrowParticleEffect(HandState state)
    {
        if (currentHandState != null)
        {
            Debug.Log($"StartThrowing called for {state.handInput}. CurrentHandState: {(state == currentHandState ? "Same" : "Different")}");
        }
        else
        {
            Debug.Log($"StartThrowing called for {state.handInput}, but currentHandState is null.");
        }

        if (state.hasSand && !state.isThrowing && !state.hasThrown)
        {
            Debug.Log($"Playing particle effect for {state.handInput} with input type: {state.lastGrabbingInput}");
            state.particleSystem.Play();
            state.isThrowing = true;
            state.hasThrown = true;
            state.hasSand = false;

            yield return new WaitForSeconds(particleEffectStopDelay);
            Debug.Log($"Stopping particle effect for {state.handInput}");
            state.particleSystem.Stop();
            state.isThrowing = false;
            state.hasThrown = false;
        }
        else
        {
            Debug.Log($"Throw conditions not met for {state.handInput}. hasSand: {state.hasSand}, isThrowing: {state.isThrowing}, hasThrown: {state.hasThrown}");
        }

        activeCoroutines[state] = null;
        yield return null;
    }

    private void StopThrowing(HandState state)
    {
        Debug.Log($"StopThrowing called for {state.handInput}");
    }

    private void StartGrabbing(HandState state)
    {
        state.isGrabbing = true;
        Debug.Log($"StartGrabbing called for {state.handInput}. isGrabbing: {state.isGrabbing}");
    }

    private void StopGrabbing(HandState state)
    {
        state.isGrabbing = false;
        Debug.Log($"StopGrabbing called for {state.handInput}. isGrabbing: {state.isGrabbing}");
    }

    public void TryGrabSandForHand(IHandInput handInput, InputTrackingManager.InputType inputType)
    {
        HandState state = handStates.Find(s => s.handInput == handInput);
        currentHandState = state;

        if (state != null)
        {
            Debug.Log($"TryGrabSandForHand called for {handInput}. hasSand: {state.hasSand}, isGrabbing: {state.isGrabbing}, hasThrown: {state.hasThrown}, InputType: {inputType}");
            if (!state.hasSand && state.isGrabbing)
            {
                state.hasSand = true;
                state.hasThrown = false;
                state.lastGrabbingInput = inputType; // Store the input type that triggered the grab
                Debug.Log($"Sand grabbed by {handInput}. hasSand: {state.hasSand}, hasThrown: {state.hasThrown}, InputType: {inputType}");
            }
            else
            {
                Debug.Log($"Cannot grab sand for {handInput}. hasSand: {state.hasSand}, isGrabbing: {state.isGrabbing}");
            }
        }
        else
        {
            Debug.LogError($"HandState not found for {handInput}");
        }
    }
}









///OLD CODE WITH HAND GRAB ONLY
//{
//    public static SandThrowManager Instance { get; private set; }

//    [System.Serializable]
//    public class HandData
//    {
//        public OVRInput.Controller controller; // Specify which hand (Left or Right)
//        public ParticleSystem particleSystem;
//    }

//    [SerializeField] private List<HandData> hands = new List<HandData>();
//    private List<HandState> handStates = new List<HandState>();
//    private HandState currentHandState;
//    private Dictionary<HandState, Coroutine> activeCoroutines = new Dictionary<HandState, Coroutine>();

//    [SerializeField] private float particleEffectStopDelay = 0.5f;

//    private class HandState
//    {
//        public IHandInput handInput;
//        public ParticleSystem particleSystem;
//        public bool hasSand;
//        public bool isThrowing;
//        public bool isGrabbing;
//        public bool hasThrown;
//    }

//    void Awake()
//    {
//        if (Instance == null)
//        {
//            Instance = this;
//        }
//        else
//        {
//            Destroy(gameObject);
//        }
//    }

//    void Start()
//    {
//        foreach (var handData in hands)
//        {
//            IHandInput input = InputTrackingManager.Instance.GetHandInput(handData.controller);
//            if (input == null)
//            {
//                Debug.LogError($"No IHandInput found for controller: {handData.controller}");
//                continue;
//            }

//            ParticleSystem ps = handData.particleSystem;
//            if (ps == null)
//            {
//                Debug.LogError($"No ParticleSystem assigned for controller: {handData.controller}");
//                continue;
//            }

//            var state = new HandState
//            {
//                handInput = input,
//                particleSystem = ps,
//                hasSand = false,
//                isThrowing = false,
//                isGrabbing = false,
//                hasThrown = false
//            };
//            handStates.Add(state);

//            Debug.Log($"Subscribed to events for {handData.controller}");
//            input.OnStartThrowing += () => StartThrowing(state);
//            input.OnStopThrowing += () => StopThrowing(state);
//            input.OnStartGrabbing += () => StartGrabbing(state);
//            input.OnStopGrabbing += () => StopGrabbing(state);
//        }
//    }

//    void OnDestroy()
//    {
//        foreach (var state in handStates)
//        {
//            state.handInput.OnStartThrowing -= () => StartThrowing(state);
//            state.handInput.OnStopThrowing -= () => StopThrowing(state);
//            state.handInput.OnStartGrabbing -= () => StartGrabbing(state);
//            state.handInput.OnStopGrabbing -= () => StopGrabbing(state);
//        }
//        if (Instance == this)
//        {
//            Instance = null;
//        }
//    }

//    private void StartThrowing(HandState state)
//    {
//        Debug.Log($"StartThrowing initiated for {state.handInput}");
//        if (activeCoroutines.ContainsKey(state) && activeCoroutines[state] != null)
//        {
//            Debug.LogError($"StartThrowing already in progress for {state.handInput}. Stopping previous coroutine.");

//            return;

//            //StopCoroutine(activeCoroutines[state]);
//        }
//        activeCoroutines[state] = StartCoroutine(ThrowParticleEffect(state));
//    }

//    IEnumerator ThrowParticleEffect(HandState state)
//    {
//        if (currentHandState != null)
//        {
//            Debug.Log($"StartThrowing called for {state.handInput}. CurrentHandState: {(state == currentHandState ? "Same" : "Different")}");
//        }
//        else
//        {
//            Debug.Log($"StartThrowing called for {state.handInput}, but currentHandState is null.");
//        }

//        //Debug.Log($"ThrowParticleEffect started for {state.handInput}. hasSand: {state.hasSand}, isThrowing: {state.isThrowing}, hasThrown: {state.hasThrown}");
//        if (state.hasSand && !state.isThrowing && !state.hasThrown)
//        {
//            Debug.Log($"Playing particle effect for {state.handInput}");
//            state.particleSystem.Play();
//            state.isThrowing = true;
//            state.hasThrown = true;
//            state.hasSand = false;

//            yield return new WaitForSeconds(particleEffectStopDelay);
//            Debug.Log($"Stopping particle effect for {state.handInput}");
//            state.particleSystem.Stop();
//            //state.particleSystem.Clear();
//            state.isThrowing = false;
//            state.hasThrown = false;
//        }
//        else
//        {
//            Debug.Log($"Throw conditions not met for {state.handInput}. hasSand: {state.hasSand}, isThrowing: {state.isThrowing}, hasThrown: {state.hasThrown}");
//        }

//        activeCoroutines[state] = null;
//        yield return null;
//    }

//    private void StopThrowing(HandState state)
//    {
//        Debug.Log($"StopThrowing called for {state.handInput}");
//    }

//    private void StartGrabbing(HandState state)
//    {
//        state.isGrabbing = true;
//        Debug.Log($"StartGrabbing called for {state.handInput}. isGrabbing: {state.isGrabbing}");
//    }

//    private void StopGrabbing(HandState state)
//    {
//        state.isGrabbing = false;
//        Debug.Log($"StopGrabbing called for {state.handInput}. isGrabbing: {state.isGrabbing}");
//    }

//    public void TryGrabSandForHand(IHandInput handInput)
//    {
//        HandState state = handStates.Find(s => s.handInput == handInput);
//        currentHandState = state;

//        if (state != null)
//        {
//            Debug.Log($"TryGrabSandForHand called for {handInput}. hasSand: {state.hasSand}, isGrabbing: {state.isGrabbing}, hasThrown: {state.hasThrown}");
//            if (!state.hasSand && state.isGrabbing)
//            {
//                state.hasSand = true;
//                state.hasThrown = false;
//                Debug.Log($"Sand grabbed by {handInput}. hasSand: {state.hasSand}, hasThrown: {state.hasThrown}");
//            }
//            else
//            {
//                Debug.Log($"Cannot grab sand for {handInput}. hasSand: {state.hasSand}, isGrabbing: {state.isGrabbing}");
//            }
//        }
//        else
//        {
//            Debug.LogError($"HandState not found for {handInput}");
//        }
//    }
//}




//{
//    public static SandThrowManager Instance { get; private set; }

//    [System.Serializable]
//    public class HandData
//    {
//        public MonoBehaviour handInput;
//        public ParticleSystem particleSystem;
//    }

//    [SerializeField] private List<HandData> hands = new List<HandData>();
//    private List<HandState> handStates = new List<HandState>();
//    private HandState currentHandState;
//    private Dictionary<HandState, Coroutine> activeCoroutines = new Dictionary<HandState, Coroutine>();

//    private class HandState
//    {
//        public IHandInput handInput;
//        public ParticleSystem particleSystem;
//        public bool hasSand;
//        public bool isThrowing;
//        public bool isGrabbing;
//        public bool hasThrown;
//    }

//    void Awake()
//    {
//        if (Instance == null)
//        {
//            Instance = this;
//        }
//        else
//        {
//            Destroy(gameObject);
//        }
//    }

//    void Start()
//    {
//        foreach (var handData in hands)
//        {
//            IHandInput input = handData.handInput as IHandInput;
//            if (input == null)
//            {
//                Debug.LogError("Assigned handInput does not implement IHandInput on " + handData.handInput.gameObject.name);
//                continue;
//            }

//            ParticleSystem ps = handData.particleSystem;
//            if (ps == null)
//            {
//                Debug.LogError("No ParticleSystem assigned for hand: " + handData.handInput.gameObject.name);
//                continue;
//            }

//            var state = new HandState
//            {
//                handInput = input,
//                particleSystem = ps,
//                hasSand = false,
//                isThrowing = false,
//                isGrabbing = false,
//                hasThrown = false
//            };
//            handStates.Add(state);

//            Debug.Log($"Subscribed to events for {input}");
//            input.OnStartThrowing += () => StartThrowing(state);
//            input.OnStopThrowing += () => StopThrowing(state);
//            input.OnStartGrabbing += () => StartGrabbing(state);
//            input.OnStopGrabbing += () => StopGrabbing(state);
//        }
//    }

//    void OnDestroy()
//    {
//        foreach (var state in handStates)
//        {
//            state.handInput.OnStartThrowing -= () => StartThrowing(state);
//            state.handInput.OnStopThrowing -= () => StopThrowing(state);
//            state.handInput.OnStartGrabbing -= () => StartGrabbing(state);
//            state.handInput.OnStopGrabbing -= () => StopGrabbing(state);
//        }
//        if (Instance == this)
//        {
//            Instance = null;
//        }
//    }

//    private void StartThrowing(HandState state)
//    {
//        Debug.LogError($"StartThrowing initiated for {state.handInput}");
//        if (activeCoroutines.ContainsKey(state) && activeCoroutines[state] != null)
//        {
//            Debug.LogError($"StartThrowing already in progress for {state.handInput}. Stopping previous coroutine.");
//            //StopCoroutine(activeCoroutines[state]);
//            return;
//        }
//        activeCoroutines[state] = StartCoroutine(ThrowParticleEffect(state));
//    }

//    IEnumerator ThrowParticleEffect(HandState state)
//    {
//        if (currentHandState != null)
//        {
//            Debug.LogError($"StartThrowing called for {state.handInput}. CurrentHandState: {(state == currentHandState ? "Same" : "Different")} - {currentHandState.handInput}");
//        }
//        else
//        {
//            Debug.LogError($"StartThrowing called for {state.handInput}, but currentHandState is null.");
//        }

//        Debug.LogError($"ThrowParticleEffect started for {state.handInput}. hasSand: {state.hasSand}, isThrowing: {state.isThrowing}, hasThrown: {state.hasThrown}");
//        if (state.hasSand && !state.isThrowing && !state.hasThrown)
//        {
//            Debug.LogError($"StartThrowing Playing particle effect for {state.handInput}");
//            state.particleSystem.Play();
//            state.isThrowing = true;
//            state.hasThrown = true;
//            state.hasSand = false;

//            yield return new WaitForSeconds(1.0f);
//            Debug.LogError($"StartThrowing Stopping particle effect for {state.handInput}");
//            state.particleSystem.Stop();
//            //state.particleSystem.Clear();
//            state.isThrowing = false;
//            state.hasThrown = false;
//        }
//        else
//        {
//            Debug.LogError($"StartThrowing Throw conditions not met for {state.handInput}. hasSand: {state.hasSand}, isThrowing: {state.isThrowing}, hasThrown: {state.hasThrown}");
//        }

//        activeCoroutines[state] = null;
//        yield return null;
//    }

//    private void StopThrowing(HandState state)
//    {
//        Debug.Log($"StopThrowing called for {state.handInput}");
//    }

//    private void StartGrabbing(HandState state)
//    {
//        state.isGrabbing = true;
//        Debug.Log($"StartGrabbing called for {state.handInput}. isGrabbing: {state.isGrabbing}");
//    }

//    private void StopGrabbing(HandState state)
//    {
//        state.isGrabbing = false;
//        Debug.Log($"StopGrabbing called for {state.handInput}. isGrabbing: {state.isGrabbing}");
//    }

//    public void TryGrabSandForHand(IHandInput handInput)
//    {
//        HandState state = handStates.Find(s => s.handInput == handInput);
//        currentHandState = state;

//        if (state != null)
//        {
//            Debug.Log($"TryGrabSandForHand called for {handInput}. hasSand: {state.hasSand}, isGrabbing: {state.isGrabbing}, hasThrown: {state.hasThrown}");
//            if (!state.hasSand && state.isGrabbing)
//            {
//                state.hasSand = true;
//                state.hasThrown = false;
//                Debug.Log($"Sand grabbed by {handInput}. hasSand: {state.hasSand}, hasThrown: {state.hasThrown}");
//            }
//            else
//            {
//                Debug.Log($"Cannot grab sand for {handInput}. hasSand: {state.hasSand}, isGrabbing: {state.isGrabbing}");
//            }
//        }
//        else
//        {
//            Debug.LogError($"HandState not found for {handInput}");
//        }
//    }
//}







//{
//    public static SandThrowManager Instance { get; private set; }

//    [System.Serializable]
//    public class HandData
//    {
//        public MonoBehaviour handInput;
//        public ParticleSystem particleSystem;
//    }

//    [SerializeField] private List<HandData> hands = new List<HandData>();
//    private List<HandState> handStates = new List<HandState>();

//    private class HandState
//    {
//        public IHandInput handInput;
//        public ParticleSystem particleSystem;
//        public bool hasSand;
//        public bool isThrowing;
//        public bool isGrabbing;
//        public bool hasThrown; // Track if the hand has thrown since last grab
//    }

//    HandState currentHandState = null;
//    Coroutine throwParticleEffectCoroutine = null;

//    void Awake()
//    {
//        if (Instance == null)
//        {
//            Instance = this;
//        }
//        //else
//        //{
//        //    Destroy(gameObject);
//        //}
//    }

//    void Start()
//    {
//        foreach (var handData in hands)
//        {
//            IHandInput input = handData.handInput as IHandInput;
//            if (input == null)
//            {
//                Debug.LogError("Assigned handInput does not implement IHandInput on " + handData.handInput.gameObject.name);
//                continue;
//            }

//            ParticleSystem ps = handData.particleSystem;
//            if (ps == null)
//            {
//                Debug.LogError("No ParticleSystem assigned for hand: " + handData.handInput.gameObject.name);
//                continue;
//            }

//            var state = new HandState
//            {
//                handInput = input,
//                particleSystem = ps,
//                hasSand = false,
//                isThrowing = false,
//                isGrabbing = false,
//                hasThrown = false
//            };
//            handStates.Add(state);

//            // Subscribe to events with proper cleanup
//            input.OnStartThrowing += () => StartThrowing(state);
//            input.OnStopThrowing += () => StopThrowing(state);
//            input.OnStartGrabbing += () => StartGrabbing(state);
//            input.OnStopGrabbing += () => StopGrabbing(state);
//        }
//    }

//    void OnDestroy()
//    {
//        foreach (var state in handStates)
//        {
//            state.handInput.OnStartThrowing -= () => StartThrowing(state);
//            state.handInput.OnStopThrowing -= () => StopThrowing(state);
//            state.handInput.OnStartGrabbing -= () => StartGrabbing(state);
//            state.handInput.OnStopGrabbing -= () => StopGrabbing(state);
//        }
//        if (Instance == this)
//        {
//            Instance = null;
//        }
//    }

//    private void StartThrowing(HandState state)
//    {
//        if (throwParticleEffectCoroutine != null)
//        {
//            return;
//        }

//        throwParticleEffectCoroutine = StartCoroutine(ThrowParticleEffect(state));
//    }

//    IEnumerator ThrowParticleEffect(HandState state)
//    {
//        if (state == currentHandState)
//        {
//            Debug.LogError($"StartThrowing called for {state.handInput} and currentHandState is the same. {currentHandState.handInput}");
//        }
//        else
//        {
//            Debug.LogError($"StartThrowing called for {state.handInput} and currentHandState is different. {currentHandState.handInput}");
//        }

//        //Debug.LogError($"StartThrowing called for {state.handInput}");
//        //Debug.LogError($"hasSand before throw : {state.hasSand}, isThrowing: {state.isThrowing}, hasThrown: {state.hasThrown}");
//        if (state.hasSand && !state.isThrowing && !state.hasThrown)
//        {
//            state.particleSystem.Play();
//            state.isThrowing = true;
//            state.hasThrown = true; // Mark as thrown
//            state.hasSand = false; // Clear sand after throwing

//            yield return new WaitForSeconds(1f);

//            state.particleSystem.Stop();
//            state.particleSystem.Clear();
//            state.isThrowing = false;
//            state.hasThrown = false;
//        }

//        yield return null;
//    }

//    private void StopThrowing(HandState state)
//    {
//        // No action needed since we stop immediately in StartThrowing
//    }

//    private void StartGrabbing(HandState state)
//    {
//        state.isGrabbing = true;
//    }

//    private void StopGrabbing(HandState state)
//    {
//        state.isGrabbing = false;
//    }

//    private void ResetAfterThrow(HandState state)
//    {

//    }

//    public void TryGrabSandForHand(IHandInput handInput)
//    {
//        HandState state = handStates.Find(s => s.handInput == handInput);
//        currentHandState = state;

//        if (state != null && !state.hasSand && state.isGrabbing)
//        {
//            Debug.LogError($"TryGrabSandForHand State found: {state != null}");
//            Debug.LogError($"TryGrabSandForHand hasSand : {state.hasSand}, isThrowing: {state.isThrowing}, hasThrown: {state.hasThrown}");

//            state.hasSand = true;
//            state.hasThrown = false;
//        }
//    }
//}











//public class SandThrowManager : MonoBehaviour
//{
//    public static SandThrowManager Instance { get; private set; }

//    [System.Serializable]
//    public class HandData
//    {
//        public MonoBehaviour handInput; // Assign the component implementing IHandInput (e.g., ControllerInput or HandTrackingInput)
//        public ParticleSystem particleSystem; // Assign the ParticleSystem for this hand (e.g., fx_ParticleThrow_LeftHand)
//    }

//    [SerializeField] private List<HandData> hands = new List<HandData>();
//    private List<HandState> handStates = new List<HandState>();

//    private class HandState
//    {
//        public IHandInput handInput;
//        public ParticleSystem particleSystem;
//        public bool hasSand;
//        public bool isThrowing;
//    }

//    void Awake()
//    {
//        if (Instance == null)
//        {
//            Instance = this;
//        }
//        //else
//        //{
//        //    Destroy(gameObject);
//        //}
//    }

//    void Start()
//    {
//        foreach (var handData in hands)
//        {
//            IHandInput input = handData.handInput as IHandInput;
//            if (input == null)
//            {
//                Debug.LogError("Assigned handInput does not implement IHandInput on " + handData.handInput.gameObject.name);
//                continue;
//            }

//            ParticleSystem ps = handData.particleSystem;
//            if (ps == null)
//            {
//                Debug.LogError("No ParticleSystem assigned for hand: " + handData.handInput.gameObject.name);
//                continue;
//            }

//            handStates.Add(new HandState
//            {
//                handInput = input,
//                particleSystem = ps,
//                hasSand = false,
//                isThrowing = false
//            });
//        }
//    }

//    void Update()
//    {
//        foreach (var state in handStates)
//        {
//            //START PARTICLE EFFECT BASED ON HAND THROW STATE
//            if (state.hasSand && state.handInput.IsThrowing())
//            {
//                if (!state.isThrowing)
//                {
//                    state.particleSystem.Play();
//                    state.isThrowing = true;
//                }
//            }
//            else if (state.isThrowing) //STOP PARTICLE EFFECT
//            {
//                state.particleSystem.Stop();
//                state.isThrowing = false;
//                state.hasSand = false;
//            }
//        }
//    }

//    public void TryGrabSandForHand(IHandInput handInput)
//    {
//        HandState state = handStates.Find(s => s.handInput == handInput);
//        if (state != null && !state.hasSand && state.handInput.IsGrabbing())
//        {
//            state.hasSand = true;
//        }
//    }

//}
