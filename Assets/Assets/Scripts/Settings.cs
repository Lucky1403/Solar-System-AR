using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [System.Serializable]
    public class PlanetTogglePair
    {
        public GameObject planetObject;
        public Toggle toggle;
    }

    [Header("Focus Mode")]
    public Toggle focusModeToggle;
    public GameObject planetListContainer;

    [Header("Planet Toggles")]
    public List<PlanetTogglePair> planetToggles;

    [Header("Other Settings")]
    public GameObject[] OrbitRings;
    public AudioSource[] audioSources;

    private void Start()
    {
        // Focus Mode Toggle
        focusModeToggle.onValueChanged.AddListener(OnFocusModeChanged);

        // Planet Toggles
        foreach (PlanetTogglePair pair in planetToggles)
        {
            PlanetTogglePair localPair = pair;

            pair.toggle.onValueChanged.AddListener(
                (isOn) => OnPlanetToggleChanged(localPair, isOn)
            );
        }

        // Initialize Focus Mode State
        OnFocusModeChanged(focusModeToggle.isOn);

        // Initialize Orbits
        foreach (GameObject orbitRing in OrbitRings)
        {
            orbitRing.SetActive(true);
        }

        // Initialize Audio
        foreach (AudioSource audio in audioSources)
        {
            audio.enabled = true;
        }
    }

    private void OnFocusModeChanged(bool isOn)
    {
        // Show/hide planet list
        planetListContainer.SetActive(isOn);

        if (!isOn)
        {
            // Focus Mode OFF -> Show all planets
            foreach (PlanetTogglePair pair in planetToggles)
            {
                pair.planetObject.SetActive(true);
            }
        }
        else
        {
            // Focus Mode ON -> Apply toggle states
            foreach (PlanetTogglePair pair in planetToggles)
            {
                pair.planetObject.SetActive(pair.toggle.isOn);
            }
        }
    }

    private void OnPlanetToggleChanged(PlanetTogglePair pair, bool isOn)
    {
        // Only allow planet toggles to affect planets when Focus Mode is ON
        if (focusModeToggle.isOn)
        {
            pair.planetObject.SetActive(isOn);
        }
    }

    public void ToggleOrbits(bool isOn)
    {
        foreach (GameObject orbitRing in OrbitRings)
        {
            orbitRing.SetActive(isOn);
        }
    }

    public void ToggleAudio(bool isOn)
    {
        foreach (AudioSource audio in audioSources)
        {
            audio.enabled = isOn;
        }
    }
}