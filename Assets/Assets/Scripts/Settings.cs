using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [Header("Planet Toggles")]
    public List<PlanetTogglePair> planetToggles;

    [System.Serializable]
    public struct PlanetTogglePair
    {
        public GameObject planetObject;
        public Toggle toggle;
    }

    [Header("Other Settings")]
    public GameObject[] OrbitRings;
    public AudioSource[] audioSources;
    
    void Start()
    {
        foreach (PlanetTogglePair pair in planetToggles)
        {
            pair.toggle.onValueChanged.AddListener((isOn) => OnPlanetToggleChanged(pair, isOn));
        }

        if(planetToggles.Count > 0)
        {
            OnPlanetToggleChanged(planetToggles[0], planetToggles[0].toggle.isOn);  
        }

        foreach (GameObject orbitRing in OrbitRings)
        {
            orbitRing.SetActive(true);
        }

        foreach (AudioSource audio in audioSources)
        {
            audio.enabled = true;
        }
    }

    private void OnPlanetToggleChanged(PlanetTogglePair selectedPair, bool isOn)
    {
       if(isOn)
        {
            foreach(PlanetTogglePair pair in planetToggles)
            {
                if(pair.toggle != selectedPair.toggle)
                {
                    pair.toggle.SetIsOnWithoutNotify(false);
                    pair.planetObject.SetActive(false);
                }
                else
                {
                    pair.planetObject.SetActive(true);
                }
            }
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
