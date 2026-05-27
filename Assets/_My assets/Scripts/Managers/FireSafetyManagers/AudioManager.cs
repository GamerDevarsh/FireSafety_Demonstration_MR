using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton instance
    public static AudioManager Instance { get; private set; }

    // Dictionary to store AudioSources for different categories (e.g., "Music", "SFX")
    private Dictionary<string, AudioSource> audioSources = new Dictionary<string, AudioSource>();

    [SerializeField] private bool dontDestroyOnLoad = true; // Option to persist across scenes
    [SerializeField] private List<AudioCategory> initialCategories = new List<AudioCategory>(); // Initial audio categories to set up

    [System.Serializable]
    public class AudioCategory
    {
        public string categoryName; // e.g., "Music", "SFX"
        public AudioSource audioSource; // The AudioSource for this category
    }

    private void Awake()
    {
        // Singleton pattern: Ensure only one instance exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Optionally make the AudioManager persist across scenes
        if (dontDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
        }

        // Initialize audio sources from the initial categories
        foreach (var category in initialCategories)
        {
            if (category.audioSource != null)
            {
                audioSources[category.categoryName] = category.audioSource;
            }
            else
            {
                Debug.LogWarning($"AudioSource not assigned for category {category.categoryName} in AudioManager!");
            }
        }
    }

    private void OnDestroy()
    {
        // Clear the instance if this object is destroyed (unless another AudioManager takes over)
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>
    /// Plays an audio clip as a one-shot (plays once and stops) using the specified category's AudioSource.
    /// If another clip is playing, it stops the current playback first.
    /// </summary>
    /// <param name="category">The category of the AudioSource (e.g., "SFX", "Music").</param>
    /// <param name="clip">The AudioClip to play.</param>
    public void PlayOneShot(string category, AudioClip clip)
    {
        if (!audioSources.ContainsKey(category))
        {
            Debug.LogWarning($"AudioSource category '{category}' not found in AudioManager!");
            return;
        }

        AudioSource source = audioSources[category];
        if (source == null || clip == null)
        {
            Debug.LogWarning($"Cannot play one-shot: AudioSource or AudioClip is null for category '{category}'!");
            return;
        }

        // Stop any currently playing audio
        if (source.isPlaying)
        {
            source.Stop();
        }

        // Disable looping and play the clip as a one-shot
        source.loop = false;
        source.PlayOneShot(clip);
        Debug.Log($"Playing one-shot clip {clip.name} in category '{category}'.");
    }

    /// <summary>
    /// Plays an audio clip in a loop using the specified category's AudioSource.
    /// If another clip is playing, it stops the current playback first.
    /// </summary>
    /// <param name="category">The category of the AudioSource (e.g., "SFX", "Music").</param>
    /// <param name="clip">The AudioClip to play in a loop.</param>
    public void PlayLooping(string category, AudioClip clip)
    {
        if (!audioSources.ContainsKey(category))
        {
            Debug.LogWarning($"AudioSource category '{category}' not found in AudioManager!");
            return;
        }

        AudioSource source = audioSources[category];
        if (source == null || clip == null)
        {
            Debug.LogWarning($"Cannot play looping: AudioSource or AudioClip is null for category '{category}'!");
            return;
        }

        // Stop any currently playing audio
        if (source.isPlaying)
        {
            source.Stop();
        }

        // Enable looping, set the clip, and play
        source.loop = true;
        source.clip = clip;
        source.Play();
        Debug.Log($"Playing looping clip {clip.name} in category '{category}'.");
    }

    /// <summary>
    /// Stops any currently playing audio in the specified category.
    /// </summary>
    /// <param name="category">The category of the AudioSource to stop (e.g., "SFX", "Music").</param>
    public void Stop(string category)
    {
        if (!audioSources.ContainsKey(category))
        {
            Debug.LogWarning($"AudioSource category '{category}' not found in AudioManager!");
            return;
        }

        AudioSource source = audioSources[category];
        if (source != null && source.isPlaying)
        {
            source.Stop();
            Debug.Log($"Stopped audio playback in category '{category}'.");
        }
    }

    /// <summary>
    /// Adds a new AudioSource category dynamically.
    /// </summary>
    /// <param name="category">The name of the category to add.</param>
    /// <param name="source">The AudioSource to associate with this category.</param>
    public void AddCategory(string category, AudioSource source)
    {
        if (audioSources.ContainsKey(category))
        {
            Debug.LogWarning($"Category '{category}' already exists in AudioManager!");
            return;
        }

        if (source == null)
        {
            Debug.LogWarning($"Cannot add category '{category}': AudioSource is null!");
            return;
        }

        audioSources[category] = source;
        Debug.Log($"Added category '{category}' to AudioManager.");
    }

    /// <summary>
    /// Removes an AudioSource category dynamically.
    /// </summary>
    /// <param name="category">The name of the category to remove.</param>
    public void RemoveCategory(string category)
    {
        if (audioSources.ContainsKey(category))
        {
            audioSources.Remove(category);
            Debug.Log($"Removed category '{category}' from AudioManager.");
        }
    }
}
