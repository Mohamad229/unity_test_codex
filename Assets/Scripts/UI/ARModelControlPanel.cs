using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DisallowMultipleComponent]
public class ARModelControlPanel : MonoBehaviour
{
    [SerializeField] private ARMultiTargetManager manager;
    [SerializeField] private Button rotateButton;
    [SerializeField] private Button colorButton;
    [SerializeField] private GameObject colorPanel;
    [SerializeField] private Button applyHexButton;
    [SerializeField] private InputField hexInputField;
    [SerializeField] private TMP_InputField tmpHexInputField;
    [SerializeField] private Text statusText;
    [SerializeField] private Text rotateButtonText;
    [SerializeField] private Text colorButtonText;
    [SerializeField] private HexColorOption[] presetColorOptions;

    private void Awake()
    {
        if (manager == null)
        {
            manager = FindAnyObjectByType<ARMultiTargetManager>();
        }

        WireButtonEvents();
        SetColorPanelVisible(false);
        SyncWithActiveTarget(manager != null ? manager.GetActiveTargetState() : null);
    }

    public void SetTmpHexInputField(TMP_InputField newTmpHexInputField)
    {
        tmpHexInputField = newTmpHexInputField;
        WireButtonEvents();
        SyncWithActiveTarget(manager != null ? manager.GetActiveTargetState() : null);
    }

    private void OnEnable()
    {
        if (manager != null)
        {
            manager.ActiveTargetChanged += SyncWithActiveTarget;
        }
    }

    private void OnDisable()
    {
        if (manager != null)
        {
            manager.ActiveTargetChanged -= SyncWithActiveTarget;
        }
    }

    public void Configure(
        ARMultiTargetManager newManager,
        Button newRotateButton,
        Button newColorButton,
        GameObject newColorPanel,
        InputField newHexInputField,
        Button newApplyHexButton,
        Text newStatusText,
        Text newRotateButtonText,
        Text newColorButtonText,
        HexColorOption[] newPresetColorOptions)
    {
        manager = newManager;
        rotateButton = newRotateButton;
        colorButton = newColorButton;
        colorPanel = newColorPanel;
        hexInputField = newHexInputField;
        applyHexButton = newApplyHexButton;
        statusText = newStatusText;
        rotateButtonText = newRotateButtonText;
        colorButtonText = newColorButtonText;
        presetColorOptions = newPresetColorOptions;

        WireButtonEvents();
        SetColorPanelVisible(false);
        SyncWithActiveTarget(manager != null ? manager.GetActiveTargetState() : null);
    }

    public void HandleRotateButtonPressed()
    {
        if (manager == null || !manager.HasActiveTargetModel())
        {
            ShowStatus("No active target");
            SyncWithActiveTarget(null);
            return;
        }

        manager.ToggleRotationForActiveTarget();
    }

    public void ToggleColorPanel()
    {
        if (colorPanel == null)
        {
            return;
        }

        SetColorPanelVisible(!colorPanel.activeSelf);
    }

    public void ApplyPresetHexColor(string hexCode)
    {
        if (!TryNormalizeHex(hexCode, out string normalizedHex, out Color parsedColor))
        {
            ShowStatus("Invalid Hex Color");
            return;
        }

        ApplyColor(parsedColor, normalizedHex);
    }

    public void ApplyHexInput()
    {
        string rawHex = GetHexInputText();
        if (!TryNormalizeHex(rawHex, out string normalizedHex, out Color parsedColor))
        {
            ShowStatus("Invalid Hex Color");
            return;
        }

        ApplyColor(parsedColor, normalizedHex);
    }

    public void SyncWithActiveTarget(ImageTargetModelBinding activeTarget)
    {
        bool hasActiveTarget = activeTarget != null && activeTarget.IsTracked;

        if (rotateButton != null)
        {
            rotateButton.interactable = hasActiveTarget;
        }

        if (!hasActiveTarget)
        {
            SetRotateButtonLabel("No Target");
            SetHexInputText(string.Empty);

            ShowStatus("No target detected");
            return;
        }

        SetRotateButtonLabel(activeTarget.RotateEnabled ? "Rotate: ON" : "Rotate: OFF");
        SetHexInputText(activeTarget.SelectedHexColor);

        ShowStatus($"Active Target: {activeTarget.TargetName}");
    }

    public void ShowStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
    }

    private void ApplyColor(Color color, string normalizedHex)
    {
        if (manager == null || !manager.HasActiveTargetModel())
        {
            ShowStatus("No active target");
            return;
        }

        manager.ApplyColorToActiveTarget(color, normalizedHex);
        SetHexInputText(normalizedHex);
    }

    private void WireButtonEvents()
    {
        if (rotateButton != null)
        {
            rotateButton.onClick.RemoveListener(HandleRotateButtonPressed);
            rotateButton.onClick.AddListener(HandleRotateButtonPressed);
        }

        if (colorButton != null)
        {
            colorButton.onClick.RemoveListener(ToggleColorPanel);
            colorButton.onClick.AddListener(ToggleColorPanel);
        }

        if (applyHexButton != null)
        {
            applyHexButton.onClick.RemoveListener(ApplyHexInput);
            applyHexButton.onClick.AddListener(ApplyHexInput);
        }

        if (hexInputField != null)
        {
            hexInputField.onEndEdit.RemoveListener(ApplySubmittedHexInput);
            hexInputField.onEndEdit.AddListener(ApplySubmittedHexInput);
        }

        if (tmpHexInputField != null)
        {
            tmpHexInputField.onSubmit.RemoveListener(ApplySubmittedHexInput);
            tmpHexInputField.onSubmit.AddListener(ApplySubmittedHexInput);
            tmpHexInputField.onEndEdit.RemoveListener(ApplySubmittedHexInput);
            tmpHexInputField.onEndEdit.AddListener(ApplySubmittedHexInput);
        }

        if (presetColorOptions == null)
        {
            return;
        }

        foreach (HexColorOption option in presetColorOptions)
        {
            if (option != null)
            {
                option.Configure(this, option.ColorName, option.HexCode);
            }
        }
    }

    private void SetColorPanelVisible(bool visible)
    {
        if (colorPanel != null)
        {
            colorPanel.SetActive(visible);
        }

        if (colorButtonText != null)
        {
            colorButtonText.text = visible ? "Color: Close" : "Color";
        }
    }

    private void SetRotateButtonLabel(string label)
    {
        if (rotateButtonText != null)
        {
            rotateButtonText.text = label;
            return;
        }

        Text text = rotateButton != null ? rotateButton.GetComponentInChildren<Text>() : null;
        if (text != null)
        {
            text.text = label;
        }
    }

    private string GetHexInputText()
    {
        if (tmpHexInputField != null)
        {
            return tmpHexInputField.text;
        }

        return hexInputField != null ? hexInputField.text : string.Empty;
    }

    private void SetHexInputText(string value)
    {
        if (hexInputField != null)
        {
            hexInputField.text = value;
        }

        if (tmpHexInputField != null)
        {
            tmpHexInputField.SetTextWithoutNotify(value);
            tmpHexInputField.ForceLabelUpdate();
        }
    }

    private void ApplySubmittedHexInput(string _)
    {
        if (string.IsNullOrWhiteSpace(GetHexInputText()))
        {
            return;
        }

        ApplyHexInput();
    }

    private bool TryNormalizeHex(string rawHex, out string normalizedHex, out Color color)
    {
        normalizedHex = string.Empty;
        color = Color.white;

        if (string.IsNullOrWhiteSpace(rawHex))
        {
            return false;
        }

        string trimmed = rawHex.Trim();
        if (trimmed.StartsWith("#"))
        {
            trimmed = trimmed.Substring(1);
        }

        if (trimmed.Length != 6)
        {
            return false;
        }

        for (int i = 0; i < trimmed.Length; i++)
        {
            char c = trimmed[i];
            bool isHex = (c >= '0' && c <= '9') ||
                         (c >= 'a' && c <= 'f') ||
                         (c >= 'A' && c <= 'F');
            if (!isHex)
            {
                return false;
            }
        }

        normalizedHex = "#" + trimmed.ToUpperInvariant();
        return ColorUtility.TryParseHtmlString(normalizedHex, out color);
    }
}
