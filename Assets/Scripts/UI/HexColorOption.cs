using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public class HexColorOption : MonoBehaviour
{
    [SerializeField] private ARModelControlPanel controlPanel;
    [SerializeField] private string colorName = "White";
    [SerializeField] private string hexCode = "#FFFFFF";
    [SerializeField] private Text label;

    private Button button;

    public string ColorName => colorName;
    public string HexCode => hexCode;

    private void Awake()
    {
        EnsureButton();
        WireClick();
        UpdateLabel();
    }

    private void OnEnable()
    {
        WireClick();
    }

    private void OnDisable()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(ApplyColor);
        }
    }

    public void Configure(ARModelControlPanel panel, string newColorName, string newHexCode)
    {
        controlPanel = panel;
        colorName = string.IsNullOrWhiteSpace(newColorName) ? colorName : newColorName;
        hexCode = string.IsNullOrWhiteSpace(newHexCode) ? hexCode : newHexCode;
        EnsureButton();
        WireClick();
        UpdateLabel();
    }

    public void ApplyColor()
    {
        if (controlPanel == null)
        {
            Debug.LogWarning($"Preset color button {name} has no ARModelControlPanel assigned.", this);
            return;
        }

        controlPanel.ApplyPresetHexColor(hexCode);
    }

    private void EnsureButton()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }
    }

    private void WireClick()
    {
        EnsureButton();
        if (button == null)
        {
            return;
        }

        button.onClick.RemoveListener(ApplyColor);
        button.onClick.AddListener(ApplyColor);
    }

    private void UpdateLabel()
    {
        if (label == null)
        {
            label = GetComponentInChildren<Text>();
        }

        if (label != null)
        {
            label.text = colorName;
        }
    }
}
