using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class GameTime : MonoBehaviour
{
    private TextMeshProUGUI uiText;

    private void Awake()
    {
        uiText = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        uiText.SetText("Elapsed time = {0:2}", Time.timeSinceLevelLoad);
    }
}