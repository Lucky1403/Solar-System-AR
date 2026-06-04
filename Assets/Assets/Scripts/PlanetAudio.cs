using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlanetAudio : MonoBehaviour
{
    //This script is also used to activate the planet name panel
    private AudioSource audioSource;
    private static AudioSource currentlyPlaying;
    public GameObject planetNameCanvas;
    public GameObject planetDetailsCanvas;
    public Button getDetailsButton;
    public float panelDisplayDuration = 2f;
    public float animationDuration = 0.5f;

    private CanvasGroup nameCanvasGroup;
    private CanvasGroup detailsCanvasGroup;
    private Coroutine hideCoroutine;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
        // Setup CanvasGroups for smooth animations
        if (planetNameCanvas != null)
        {
            nameCanvasGroup = planetNameCanvas.GetComponent<CanvasGroup>();
            if (nameCanvasGroup == null)
            {
                nameCanvasGroup = planetNameCanvas.AddComponent<CanvasGroup>();
            }
            nameCanvasGroup.alpha = 0f;
            planetNameCanvas.SetActive(false);
        }

        if (planetDetailsCanvas != null)
        {
            detailsCanvasGroup = planetDetailsCanvas.GetComponent<CanvasGroup>();
            if (detailsCanvasGroup == null)
            {
                detailsCanvasGroup = planetDetailsCanvas.AddComponent<CanvasGroup>();
            }
            detailsCanvasGroup.alpha = 0f;
            planetDetailsCanvas.SetActive(false);
        }

        // Setup Get Details button
        if (getDetailsButton != null)
        {
            getDetailsButton.onClick.AddListener(OnGetDetailsClicked);
        }
    }

    void OnMouseDown()
    {
        if (currentlyPlaying != null && currentlyPlaying != audioSource)
        {
            currentlyPlaying.Stop();
        }

        audioSource.Play();

        // Stop any existing hide coroutine
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        // Show planet name panel with animation
        StartCoroutine(ShowPlanetNamePanel());

        currentlyPlaying = audioSource;
    }

    IEnumerator ShowPlanetNamePanel()
    {
        // Ensure canvas is active and fade in
        planetNameCanvas.SetActive(true);
        
        // Fade in animation
        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            nameCanvasGroup.alpha = Mathf.Clamp01(elapsed / animationDuration);
            yield return null;
        }
        nameCanvasGroup.alpha = 1f;

        // Schedule auto-hide after display duration
        hideCoroutine = StartCoroutine(HidePlanetNamePanelAfterDelay());
    }

    IEnumerator HidePlanetNamePanelAfterDelay()
    {
        yield return new WaitForSeconds(panelDisplayDuration);
        StartCoroutine(HidePlanetNamePanel());
    }

    void OnGetDetailsClicked()
    {
        // Stop auto-hide coroutine
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        // Hide name panel and show details panel
        StartCoroutine(SwitchToDetailsPanel());
    }

    IEnumerator SwitchToDetailsPanel()
    {
        // Fade out name panel
        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            nameCanvasGroup.alpha = Mathf.Clamp01(1f - (elapsed / animationDuration));
            yield return null;
        }
        nameCanvasGroup.alpha = 0f;
        planetNameCanvas.SetActive(false);

        // Fade in details panel
        if (planetDetailsCanvas != null)
        {
            planetDetailsCanvas.SetActive(true);
            elapsed = 0f;
            while (elapsed < animationDuration)
            {
                elapsed += Time.deltaTime;
                detailsCanvasGroup.alpha = Mathf.Clamp01(elapsed / animationDuration);
                yield return null;
            }
            detailsCanvasGroup.alpha = 1f;
        }
    }

    IEnumerator HidePlanetNamePanel()
    {
        // Fade out animation
        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            nameCanvasGroup.alpha = Mathf.Clamp01(1f - (elapsed / animationDuration));
            yield return null;
        }
        nameCanvasGroup.alpha = 0f;
        planetNameCanvas.SetActive(false);
    }

    // Call this from details panel to go back
    public void HideDetailsPanel()
    {
        if (planetDetailsCanvas != null && planetDetailsCanvas.activeSelf)
        {
            StartCoroutine(HideDetailsPanelCoroutine());
        }
    }

    IEnumerator HideDetailsPanelCoroutine()
    {
        // Fade out animation
        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            detailsCanvasGroup.alpha = Mathf.Clamp01(1f - (elapsed / animationDuration));
            yield return null;
        }
        detailsCanvasGroup.alpha = 0f;
        planetDetailsCanvas.SetActive(false);
    }
}
