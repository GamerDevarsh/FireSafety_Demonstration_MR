using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireComponent : MonoBehaviour, IFire
{
    [SerializeField] private FireTypeSO fireTypeSO;
    [SerializeField] private PopupViewController completionViewController;
    [SerializeField] private float extinguishDuration = 5f; // Time (in seconds) to fully extinguish the fire

    [Header("Audio Clips")]
    [SerializeField] private AudioClip completionSound;

    private bool isExtinguished = false;
    private bool isBeingExtinguished = false;
    private List<ParticleSystem> fireParticleSystems = new List<ParticleSystem>(); // List of all particle systems (parent and children)
    private List<int> initialMaxParticles = new List<int>(); // Store initial maxParticles to restore if needed
    private List<int> currentMaxParticles = new List<int>(); // Track current maxParticles during extinguishing
    private float extinguishProgress = 0f; // Progress from 0 (full fire) to 1 (extinguished)
    private ExtinguisherComponent currentExtinguisherComponent; // Reference to the extinguisher component

    Coroutine extinguishCoroutine = null; // Reference to the coroutine for extinguishing

    public FireType Type => fireTypeSO.Type;
    public bool IsExtinguished => isExtinguished;

    private void Awake()
    {
        // Collect all particle systems (parent and children)
        CollectParticleSystems();
    }

    private void Start()
    {
        // Store initial maxParticles for each particle system
        for (int i = 0; i < fireParticleSystems.Count; i++)
        {
            var main = fireParticleSystems[i].main;
            int initialMax = main.maxParticles;
            initialMaxParticles.Add(initialMax);
            currentMaxParticles.Add(initialMax);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isExtinguished || isBeingExtinguished) return;

        if (TryGetExtinguisherInParent(other.gameObject, out var extinguisher))
        {
            Debug.LogError("OnTriggerEnter called on FireComponent " + this + "  " + other.gameObject.name);
            if (extinguisher.CanExtinguish(Type))
            {
                currentExtinguisherComponent = extinguisher;
                isBeingExtinguished = true;
                extinguishCoroutine = StartCoroutine(ExtinguishOverTime());
            }
            else
            {
                EventManager.NotifyIncorrectExtinguisher(); // Notify when incorrect extinguisher is used
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (TryGetExtinguisherInParent(other.gameObject, out var extinguisher))
        {
            isBeingExtinguished = false;
        }
    }

    private void CollectParticleSystems()
    {
        // Get the particle system on this GameObject (VFX_Fire_01_Big_Simple)
        if (TryGetComponent<ParticleSystem>(out var parentPS))
        {
            fireParticleSystems.Add(parentPS);
        }

        // Get all child particle systems
        ParticleSystem[] childParticleSystems = GetComponentsInChildren<ParticleSystem>();
        foreach (var ps in childParticleSystems)
        {
            if (ps != parentPS) // Avoid adding the parent again
            {
                fireParticleSystems.Add(ps);
            }
        }

        if (fireParticleSystems.Count == 0)
        {
            Debug.LogWarning("No particle systems found on FireComponent or its children!", this);
        }
    }

    private IEnumerator ExtinguishOverTime()
    {
        float elapsedTime = 0f;

        while (elapsedTime < extinguishDuration && !isExtinguished)
        {
            if (isBeingExtinguished)
            {
                elapsedTime += Time.deltaTime;

                // Calculate progress (0 to 1)
                extinguishProgress = Mathf.Clamp01(elapsedTime / extinguishDuration);
                Debug.Log($"Extinguishing fire... {elapsedTime:F2}/{extinguishDuration:F2} Progress: {extinguishProgress:F2}");

                // Reduce maxParticles for all particle systems
                for (int i = 0; i < fireParticleSystems.Count; i++)
                {
                    var ps = fireParticleSystems[i];
                    var main = ps.main;
                    int initialMax = initialMaxParticles[i];
                    int newMax = Mathf.RoundToInt(Mathf.Lerp(initialMax, 0f, extinguishProgress));
                    currentMaxParticles[i] = newMax;

                    // Update maxParticles
                    main.maxParticles = newMax;

                    // Optional: Scale particle size for smoother visual fade
                    main.startSizeMultiplier = Mathf.Lerp(1f, 0.3f, extinguishProgress); // Tweak 0.3f as needed
                }



                // Check if fully extinguished
                if (extinguishProgress >= 1f)
                {
                    Extinguish();

                    if (currentExtinguisherComponent != null)
                    {
                        yield return new WaitForSeconds(4f);
                        if (completionSound != null)
                            AudioManager.Instance.PlayOneShot("InteractionSounds", completionSound);
                        //currentExtinguisherComponent.OnTriggerReleased();
                        currentExtinguisherComponent.DisableAllGrabsOnFinish();
                        completionViewController.ShowPopup(PopupName.CompletionPopup);

                    }
                    yield break;
                }
            }

            yield return null;
        }
    }



    public void Extinguish()
    {
        isExtinguished = true;
        isBeingExtinguished = false;

        if (extinguishCoroutine != null)
        {
            StopCoroutine(extinguishCoroutine);
            extinguishCoroutine = null;
        }

        // Stop all particle systems and set maxParticles to 0
        foreach (var ps in fireParticleSystems)
        {
            var main = ps.main;
            main.maxParticles = 0;

            ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        AudioSource fireaudioSource = GetComponentInChildren<AudioSource>();
        if (fireaudioSource != null)
        {
            fireaudioSource.Stop();
        }
    }

    // Optional: Reset method if you need to restart the fire (e.g., for retry)
    public void ResetFire()
    {
        isExtinguished = false;
        isBeingExtinguished = false;
        extinguishProgress = 0f;

        // Restore initial maxParticles and play particle systems
        for (int i = 0; i < fireParticleSystems.Count; i++)
        {
            var main = fireParticleSystems[i].main;
            main.maxParticles = initialMaxParticles[i];
            currentMaxParticles[i] = initialMaxParticles[i];
            if (!fireParticleSystems[i].isPlaying)
            {
                fireParticleSystems[i].Play();
            }
        }
    }

    private bool TryGetExtinguisherInParent(GameObject obj, out ExtinguisherComponent extinguisher)
    {
        extinguisher = null;
        Transform current = obj.transform;

        // Traverse up the hierarchy until a component is found or no parent remains
        while (current != null)
        {
            if (current.TryGetComponent<ExtinguisherComponent>(out extinguisher))
            {
                return true;
            }
            current = current.parent;
        }
        return false;
    }
    //[SerializeField] private FireTypeSO fireTypeSO;
    //[SerializeField] private PopupViewController completionViewController;
    //[SerializeField] private float extinguishDuration = 5f; // Time (in seconds) to fully extinguish the fire

    ////[SerializeField] private float extinguishRatePerSecond = 20f; // Rate at which emission decreases per second while spraying

    //private bool isExtinguished = false;
    //private bool isBeingExtinguished = false;
    //private List<ParticleSystem> fireParticleSystems = new List<ParticleSystem>(); // List of all particle systems (parent and children)
    //private List<float> initialEmissionRates = new List<float>(); // Store initial emission rates to restore if needed
    //private List<float> currentEmissionRates = new List<float>(); // Track current emission rates during extinguishing
    //private float extinguishProgress = 0f; // Progress from 0 (full fire) to 1 (extinguished)
    //private ExtinguisherComponent currentExtinguisherComponent; // Reference to the extinguisher component

    //Coroutine extinguishCoroutine = null; // Reference to the coroutine for extinguishing

    //public FireType Type => fireTypeSO.Type;
    //public bool IsExtinguished => isExtinguished;

    //private void Awake()
    //{
    //    // Collect all particle systems (parent and children)
    //    CollectParticleSystems();
    //}

    //private void Start()
    //{
    //    // Store initial emission rates for each particle system
    //    for (int i = 0; i < fireParticleSystems.Count; i++)
    //    {
    //        var emission = fireParticleSystems[i].emission;
    //        float initialRate = emission.rateOverTime.constant;
    //        initialEmissionRates.Add(initialRate);
    //        currentEmissionRates.Add(initialRate);
    //    }
    //}
    //private void OnTriggerEnter(Collider other)
    //{

    //    if (isExtinguished || isBeingExtinguished) return;

    //    if (TryGetExtinguisherInParent(other.gameObject, out var extinguisher))
    //    {
    //        Debug.LogError("OnTriggerEnter called on FireComponent " + this + "  " + other.gameObject.name);
    //        if (extinguisher.CanExtinguish(Type))
    //        {
    //            currentExtinguisherComponent = extinguisher;
    //            isBeingExtinguished = true;
    //            extinguishCoroutine = StartCoroutine(ExtinguishOverTime());
    //        }
    //        else
    //        {
    //            EventManager.NotifyIncorrectExtinguisher(); // Notify when incorrect extinguisher is used
    //        }
    //    }
    //}

    //private void OnTriggerExit(Collider other)
    //{
    //    if (TryGetExtinguisherInParent(other.gameObject, out var extinguisher))
    //    {
    //        isBeingExtinguished = false;
    //    }
    //}

    //private void CollectParticleSystems()
    //{
    //    // Get the particle system on this GameObject (VFX_Fire_01_Big_Simple)
    //    if (TryGetComponent<ParticleSystem>(out var parentPS))
    //    {
    //        fireParticleSystems.Add(parentPS);
    //    }

    //    // Get all child particle systems
    //    ParticleSystem[] childParticleSystems = GetComponentsInChildren<ParticleSystem>();
    //    foreach (var ps in childParticleSystems)
    //    {
    //        if (ps != parentPS) // Avoid adding the parent again
    //        {
    //            fireParticleSystems.Add(ps);
    //        }
    //    }

    //    if (fireParticleSystems.Count == 0)
    //    {
    //        Debug.LogWarning("No particle systems found on FireComponent or its children!", this);
    //    }
    //}

    //private IEnumerator ExtinguishOverTime()
    //{
    //    float elapsedTime = 0f;

    //    while (elapsedTime < extinguishDuration && !isExtinguished)
    //    {
    //        if (isBeingExtinguished)
    //        {
    //            elapsedTime += Time.deltaTime;

    //            // Calculate progress (0 to 1)
    //            extinguishProgress = Mathf.Clamp01(elapsedTime / extinguishDuration);
    //            Debug.Log($"Extinguishing fire... {elapsedTime:F2}/{extinguishDuration:F2} Progress: {extinguishProgress:F2}");

    //            // Reduce emission rates and optionally scale particle properties for all particle systems
    //            for (int i = 0; i < fireParticleSystems.Count; i++)
    //            {
    //                var ps = fireParticleSystems[i];
    //                var emission = ps.emission;
    //                float initialRate = initialEmissionRates[i];
    //                float newRate = Mathf.Lerp(initialRate, 0f, extinguishProgress);
    //                currentEmissionRates[i] = newRate;

    //                // Update emission rate
    //                emission.rateOverTime = newRate;

    //                // Optional: Scale particle size for smoother visual fade
    //                var main = ps.main;
    //                main.startSizeMultiplier = Mathf.Lerp(1f, 0.3f, extinguishProgress); // Tweak 0.3f as needed
    //            }

    //            // Check if fully extinguished
    //            if (extinguishProgress >= 1f)
    //            {
    //                Extinguish();

    //                if (currentExtinguisherComponent != null)
    //                {
    //                    currentExtinguisherComponent.OnTriggerReleased();
    //                }
    //                //EventManager.NotifyFireExtinguished(this);
    //                completionViewController.ShowPopup(PopupName.CompletionPopup);
    //                yield break;
    //            }
    //        }

    //        yield return null;
    //    }
    //}

    //public void Extinguish()
    //{
    //    isExtinguished = true;
    //    isBeingExtinguished = false;

    //    if (extinguishCoroutine != null)
    //    {
    //        StopCoroutine(extinguishCoroutine);
    //        extinguishCoroutine = null;
    //    }

    //    // Stop all particle systems
    //    foreach (var ps in fireParticleSystems)
    //    {
    //        //ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    //        var emission = ps.emission;
    //        emission.rateOverTime = 0f;
    //    }

    //    AudioSource fireaudioSource = GetComponentInChildren<AudioSource>();
    //    if (fireaudioSource != null)
    //    {
    //        fireaudioSource.Stop();
    //    }
    //}

    //// Optional: Reset method if you need to restart the fire (e.g., for retry)
    //public void ResetFire()
    //{
    //    isExtinguished = false;
    //    isBeingExtinguished = false;
    //    extinguishProgress = 0f;

    //    // Restore initial emission rates and play particle systems
    //    for (int i = 0; i < fireParticleSystems.Count; i++)
    //    {
    //        var emission = fireParticleSystems[i].emission;
    //        emission.rateOverTime = initialEmissionRates[i];
    //        currentEmissionRates[i] = initialEmissionRates[i];
    //        if (!fireParticleSystems[i].isPlaying)
    //        {
    //            fireParticleSystems[i].Play();
    //        }
    //    }
    //}

    //private bool TryGetExtinguisherInParent(GameObject obj, out ExtinguisherComponent extinguisher)
    //{
    //    extinguisher = null;
    //    Transform current = obj.transform;

    //    // Traverse up the hierarchy until a component is found or no parent remains
    //    while (current != null)
    //    {
    //        if (current.TryGetComponent<ExtinguisherComponent>(out extinguisher))
    //        {
    //            return true;
    //        }
    //        current = current.parent;
    //    }
    //    return false;
    //}
}
//using UISystem;
//using UnityEngine;

//public class FireComponent : MonoBehaviour, IFire
//{
//    [SerializeField] private FireTypeSO fireTypeSO;
//    [SerializeField] private PopupViewController completionViewController;
//    private bool isExtinguished = false;

//    public FireType Type => fireTypeSO.Type;
//    public bool IsExtinguished => isExtinguished;

//    private void OnTriggerEnter(Collider other)
//    {
//        if (other.TryGetComponent<ExtinguisherComponent>(out var extinguisher) && !isExtinguished)
//        {
//            if (extinguisher.CanExtinguish(Type))
//            {
//                Extinguish();
//                EventManager.NotifyFireExtinguished(this);
//                completionViewController.ShowPopup(PopupName.CompletionPopup);
//            }
//        }
//    }

//    public void Extinguish()
//    {
//        isExtinguished = true;
//        if (TryGetComponent<ParticleSystem>(out var ps)) ps.Stop();
//    }
//}