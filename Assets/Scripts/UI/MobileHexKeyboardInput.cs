using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_InputField))]
public class MobileHexKeyboardInput : MonoBehaviour, IPointerClickHandler, ISelectHandler
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private ARModelControlPanel controlPanel;
    [SerializeField] private bool applyWhenKeyboardDone = true;

    private TouchScreenKeyboard keyboard;
    private bool keyboardOpen;

    private void Awake()
    {
        if (inputField == null)
        {
            inputField = GetComponent<TMP_InputField>();
        }
    }

    private void Update()
    {
        if (!keyboardOpen || keyboard == null)
        {
            return;
        }

        if (keyboard.status == TouchScreenKeyboard.Status.Visible)
        {
            SyncKeyboardTextToField();
            return;
        }

        if (keyboard.status == TouchScreenKeyboard.Status.Done)
        {
            SyncKeyboardTextToField();
            keyboardOpen = false;
            keyboard = null;

            if (applyWhenKeyboardDone && controlPanel != null)
            {
                controlPanel.ApplyHexInput();
            }

            return;
        }

        if (keyboard.status == TouchScreenKeyboard.Status.Canceled || keyboard.status == TouchScreenKeyboard.Status.LostFocus)
        {
            SyncKeyboardTextToField();
            keyboardOpen = false;
            keyboard = null;
        }
    }

    public void Configure(ARModelControlPanel panel, TMP_InputField field)
    {
        controlPanel = panel;
        inputField = field != null ? field : GetComponent<TMP_InputField>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OpenKeyboard();
    }

    public void OnSelect(BaseEventData eventData)
    {
        OpenKeyboard();
    }

    public void OpenKeyboard()
    {
        if (inputField == null)
        {
            inputField = GetComponent<TMP_InputField>();
        }

        string currentText = inputField != null ? inputField.text : string.Empty;
        keyboard = TouchScreenKeyboard.Open(currentText, TouchScreenKeyboardType.ASCIICapable, false, false, false, false, "#RRGGBB", 7);
        keyboardOpen = keyboard != null;
    }

    private void SyncKeyboardTextToField()
    {
        if (inputField == null || keyboard == null)
        {
            return;
        }

        string nextText = keyboard.text ?? string.Empty;
        if (nextText.Length > 7)
        {
            nextText = nextText.Substring(0, 7);
            keyboard.text = nextText;
        }

        if (inputField.text == nextText)
        {
            return;
        }

        inputField.SetTextWithoutNotify(nextText);
        inputField.stringPosition = inputField.text.Length;
        inputField.caretPosition = inputField.text.Length;
        inputField.ForceLabelUpdate();
    }
}
