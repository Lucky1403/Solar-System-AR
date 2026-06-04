using UnityEngine;

public class FocusModeManager : MonoBehaviour
{
    public GameObject planetList;

    public void TogglePlanetList(bool isOn)
    {
        planetList.SetActive(isOn);
    }
}