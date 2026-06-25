using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Vuforia;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

[DisallowMultipleComponent]
public class ARImageTargetCubeController : MonoBehaviour
{
    private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorProperty = Shader.PropertyToID("_Color");

    [Header("Cube")]
    [SerializeField, Min(0.001f)] private float cubeScale = 0.1f;
    [SerializeField, Min(0f)] private float rotationSpeed = 90f;

    private static readonly Color[] CubeColors =
    {
        Color.red,
        Color.green,
        Color.blue,
        Color.yellow,
        Color.white,
        Color.black,
        Color.cyan,
        Color.magenta
    };

    private ObserverBehaviour observerBehaviour;
    private GameObject cube;
    private Renderer cubeRenderer;
    private Material cubeMaterialInstance;
    private MaterialPropertyBlock cubePropertyBlock;
    private int colorIndex;
    private bool targetVisible;
    private bool rotateX;
    private bool rotateY;
    private bool rotateZ;
    private Text colorText;
    private Button rotateXButton;
    private Button rotateYButton;
    private Button rotateZButton;
    private Text rotateXText;
    private Text rotateYText;
    private Text rotateZText;

    private void Awake()
    {
        observerBehaviour = GetComponent<ObserverBehaviour>();
        if (observerBehaviour == null)
        {
            Debug.LogWarning($"{nameof(ARImageTargetCubeController)} requires an ObserverBehaviour on the same GameObject. No Image Target tracking callbacks will be used.", this);
        }

        EnsureCube();
        SetCubeVisible(false);
        EnsureMobileUi();
    }

    private void OnEnable()
    {
        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }
    }

    private void Start()
    {
        if (observerBehaviour != null)
        {
            SetTrackingVisible(IsTargetFound(observerBehaviour.TargetStatus.Status));
        }
    }

    private void OnDisable()
    {
        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }

    private void OnDestroy()
    {
        if (cubeMaterialInstance != null)
        {
            Destroy(cubeMaterialInstance);
        }
    }

    private void Update()
    {
        if (!targetVisible || cube == null)
        {
            return;
        }

        var rotation = Vector3.zero;
        if (rotateX)
        {
            rotation.x = 1f;
        }

        if (rotateY)
        {
            rotation.y = 1f;
        }

        if (rotateZ)
        {
            rotation.z = 1f;
        }

        if (rotation != Vector3.zero)
        {
            cube.transform.Rotate(rotation.normalized * rotationSpeed * Time.deltaTime, Space.Self);
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        SetTrackingVisible(IsTargetFound(targetStatus.Status));
    }

    private static bool IsTargetFound(Status status)
    {
        return status == Status.TRACKED || status == Status.EXTENDED_TRACKED;
    }

    private void SetTrackingVisible(bool visible)
    {
        if (targetVisible == visible)
        {
            return;
        }

        targetVisible = visible;
        SetCubeVisible(visible);
        Debug.Log(visible ? "Target Found" : "Target Lost", this);
    }

    private void EnsureCube()
    {
        if (cube != null)
        {
            return;
        }

        cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Runtime AR Target Cube";
        cube.transform.SetParent(transform, false);
        cube.transform.localPosition = Vector3.zero;
        cube.transform.localRotation = Quaternion.identity;
        cube.transform.localScale = Vector3.one * cubeScale;

        cubeRenderer = cube.GetComponent<Renderer>();
        if (cubeRenderer != null)
        {
            cubeMaterialInstance = CreateCubeMaterial(cubeRenderer.sharedMaterial);
            cubeRenderer.sharedMaterial = cubeMaterialInstance;
            cubePropertyBlock = new MaterialPropertyBlock();
            ApplyCubeColor();
        }

        Debug.Log("Cube Spawned", this);
    }

    private void SetCubeVisible(bool visible)
    {
        if (cube != null && cube.activeSelf != visible)
        {
            cube.SetActive(visible);
        }
    }

    private void EnsureMobileUi()
    {
        EnsureEventSystem();

        const string canvasName = "AR Image Target Cube UI";
        var existingCanvasObject = GameObject.Find(canvasName);
        Canvas canvas;
        if (existingCanvasObject != null && existingCanvasObject.TryGetComponent(out canvas))
        {
            return;
        }

        var canvasObject = new GameObject(canvasName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        var bar = CreateBottomBar(canvasObject.transform);
        CreateButton(bar, "Color: Red", new Vector2(0f, 0f), ChangeCubeColor, out colorText, out _);
        rotateXButton = CreateButton(bar, "X: OFF", new Vector2(1f, 0f), ToggleRotateX, out rotateXText, out _);
        rotateYButton = CreateButton(bar, "Y: OFF", new Vector2(2f, 0f), ToggleRotateY, out rotateYText, out _);
        rotateZButton = CreateButton(bar, "Z: OFF", new Vector2(3f, 0f), ToggleRotateZ, out rotateZText, out _);
        UpdateColorText();
        RefreshRotationButtons();
    }

    private static void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null)
        {
            return;
        }

        var eventSystemObject = new GameObject("EventSystem", typeof(EventSystem));

#if ENABLE_INPUT_SYSTEM
        eventSystemObject.AddComponent<InputSystemUIInputModule>();
#elif ENABLE_LEGACY_INPUT_MANAGER
        eventSystemObject.AddComponent<StandaloneInputModule>();
#else
        Debug.LogWarning("Created EventSystem, but no supported UI input module compile symbol is enabled. Enable the Input System package or legacy input manager for UI buttons.");
#endif
    }

    private static RectTransform CreateBottomBar(Transform parent)
    {
        var barObject = new GameObject("Bottom Button Bar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        var bar = barObject.GetComponent<RectTransform>();
        bar.SetParent(parent, false);
        bar.anchorMin = new Vector2(0f, 0f);
        bar.anchorMax = new Vector2(1f, 0f);
        bar.pivot = new Vector2(0.5f, 0f);
        bar.anchoredPosition = new Vector2(0f, 32f);
        bar.sizeDelta = new Vector2(-48f, 150f);

        var layout = barObject.GetComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(0, 0, 0, 0);
        layout.spacing = 14f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;

        return bar;
    }

    private static Button CreateButton(Transform parent, string label, Vector2 order, UnityEngine.Events.UnityAction onClick, out Text text, out UnityEngine.UI.Image image)
    {
        var buttonObject = new GameObject($"{label} Button", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button), typeof(LayoutElement));
        buttonObject.transform.SetParent(parent, false);
        buttonObject.transform.SetSiblingIndex(Mathf.RoundToInt(order.x));

        image = buttonObject.GetComponent<UnityEngine.UI.Image>();
        image.color = new Color(0.12f, 0.12f, 0.12f, 0.92f);

        var button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(onClick);

        var layoutElement = buttonObject.GetComponent<LayoutElement>();
        layoutElement.minHeight = 120f;
        layoutElement.preferredHeight = 120f;
        layoutElement.minWidth = 210f;

        var textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(buttonObject.transform, false);

        var textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10f, 8f);
        textRect.offsetMax = new Vector2(-10f, -8f);

        text = textObject.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 38;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 22;
        text.resizeTextMaxSize = 38;
        text.color = Color.white;

        return button;
    }

    private void ChangeCubeColor()
    {
        if (cubeRenderer == null)
        {
            Debug.LogWarning("Cube Color Changed requested, but no cube renderer is available.", this);
            return;
        }

        colorIndex = (colorIndex + 1) % CubeColors.Length;
        ApplyCubeColor();
        UpdateColorText();
        Debug.Log("Cube Color Changed", this);
    }

    private static Material CreateCubeMaterial(Material sourceMaterial)
    {
        var shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null)
        {
            shader = Shader.Find("Universal Render Pipeline/Lit");
        }

        if (shader == null)
        {
            shader = Shader.Find("Unlit/Color");
        }

        return shader != null ? new Material(shader) : new Material(sourceMaterial);
    }

    private void ApplyCubeColor()
    {
        var color = CubeColors[colorIndex];

        if (cubeMaterialInstance != null)
        {
            if (cubeMaterialInstance.HasProperty(BaseColorProperty))
            {
                cubeMaterialInstance.SetColor(BaseColorProperty, color);
            }

            if (cubeMaterialInstance.HasProperty(ColorProperty))
            {
                cubeMaterialInstance.SetColor(ColorProperty, color);
            }

            cubeMaterialInstance.color = color;
        }

        if (cubeRenderer != null)
        {
            cubePropertyBlock ??= new MaterialPropertyBlock();
            cubeRenderer.GetPropertyBlock(cubePropertyBlock);
            cubePropertyBlock.SetColor(BaseColorProperty, color);
            cubePropertyBlock.SetColor(ColorProperty, color);
            cubeRenderer.SetPropertyBlock(cubePropertyBlock);
        }
    }

    private void UpdateColorText()
    {
        if (colorText != null)
        {
            colorText.text = $"Color: {GetColorName(colorIndex)}";
        }
    }

    private static string GetColorName(int index)
    {
        switch (index)
        {
            case 0:
                return "Red";
            case 1:
                return "Green";
            case 2:
                return "Blue";
            case 3:
                return "Yellow";
            case 4:
                return "White";
            case 5:
                return "Black";
            case 6:
                return "Cyan";
            case 7:
                return "Magenta";
            default:
                return "Color";
        }
    }

    private void ToggleRotateX()
    {
        rotateX = !rotateX;
        RefreshRotationButtons();
        Debug.Log($"Rotate X {(rotateX ? "Enabled" : "Disabled")}", this);
    }

    private void ToggleRotateY()
    {
        rotateY = !rotateY;
        RefreshRotationButtons();
        Debug.Log($"Rotate Y {(rotateY ? "Enabled" : "Disabled")}", this);
    }

    private void ToggleRotateZ()
    {
        rotateZ = !rotateZ;
        RefreshRotationButtons();
        Debug.Log($"Rotate Z {(rotateZ ? "Enabled" : "Disabled")}", this);
    }

    private void RefreshRotationButtons()
    {
        RefreshRotationButton(rotateXButton, rotateXText, rotateX, "X");
        RefreshRotationButton(rotateYButton, rotateYText, rotateY, "Y");
        RefreshRotationButton(rotateZButton, rotateZText, rotateZ, "Z");
    }

    private static void RefreshRotationButton(Button button, Text text, bool active, string axis)
    {
        if (text != null)
        {
            text.text = $"{axis}: {(active ? "ON" : "OFF")}";
        }

        if (button != null && button.targetGraphic is UnityEngine.UI.Image image)
        {
            image.color = active ? new Color(0.05f, 0.42f, 0.95f, 0.95f) : new Color(0.12f, 0.12f, 0.12f, 0.92f);
        }
    }
}
