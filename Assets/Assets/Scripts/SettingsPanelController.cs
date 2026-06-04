using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelController : MonoBehaviour
{
    public ScrollRect scrollRect;

    private void OnEnable()
    {
        StartCoroutine(ResetScroll());
    }

    private IEnumerator ResetScroll()
    {
        yield return null;

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(
            scrollRect.content
        );

        scrollRect.verticalNormalizedPosition = 1f;
    }
}