using UnityEngine;
using Vuforia;

public enum ARPrimitiveModelType
{
    Cylinder,
    Cone,
    Cube,
    Sphere,
    Capsule
}

[DisallowMultipleComponent]
[RequireComponent(typeof(ObserverBehaviour))]
public class ImageTargetModelBinding : MonoBehaviour
{
    [Header("Tracking")]
    [SerializeField] private ARMultiTargetManager manager;
    [SerializeField] private ObserverBehaviour observerBehaviour;
    [SerializeField] private bool showDuringExtendedTracking;

    [Header("Model")]
    [SerializeField] private ARPrimitiveModelType modelType = ARPrimitiveModelType.Cube;
    [SerializeField] private GameObject modelPrefab;
    [SerializeField] private Vector3 modelLocalOffset = new Vector3(0f, 0.05f, 0f);
    [SerializeField] private Vector3 modelLocalScale = new Vector3(0.1f, 0.1f, 0.1f);
    [SerializeField] private bool autoLiftModelAboveTarget = true;
    [SerializeField] private float surfaceGap = 0.02f;
    [SerializeField] private float rotationSpeed = 90f;

    [Header("Default State")]
    [SerializeField] private string defaultHexColor = "#FFFFFF";

    private GameObject modelInstance;
    private Renderer modelRenderer;
    private Material materialInstance;
    private Color selectedColor = Color.white;
    private string selectedHexColor = "#FFFFFF";
    private bool rotateEnabled;
    private bool isTracked;
    private bool isActiveTarget;
    private Quaternion savedLocalRotation = Quaternion.identity;

    public string TargetName => observerBehaviour != null && !string.IsNullOrWhiteSpace(observerBehaviour.TargetName)
        ? observerBehaviour.TargetName
        : gameObject.name;

    public ARPrimitiveModelType ModelType => modelType;
    public bool IsTracked => isTracked;
    public bool IsActiveTarget => isActiveTarget;
    public bool RotateEnabled => rotateEnabled;
    public string SelectedHexColor => selectedHexColor;
    public Color SelectedColor => selectedColor;
    public Quaternion SavedLocalRotation => savedLocalRotation;

    private void Awake()
    {
        EnsureObserver();
        NormalizeAndApplyDefaultColor();

        if (manager == null)
        {
            manager = FindAnyObjectByType<ARMultiTargetManager>();
        }
    }

    private void OnEnable()
    {
        EnsureObserver();

        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged += HandleTargetStatusChanged;
        }

        if (manager != null)
        {
            manager.RegisterTarget(this);
        }
    }

    private void OnDisable()
    {
        ForceHideModel();

        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged -= HandleTargetStatusChanged;
        }

        if (manager != null)
        {
            manager.UnregisterTarget(this);
        }
    }

    private void Update()
    {
        SyncTrackingFromObserver();

        if ((!isTracked || !isActiveTarget) && modelInstance != null && modelInstance.activeSelf)
        {
            SetModelVisible(false, false);
        }

        if (!isTracked || !isActiveTarget || !rotateEnabled || modelInstance == null || !modelInstance.activeSelf)
        {
            return;
        }

        Vector3 delta = Vector3.one * (rotationSpeed * Time.deltaTime);
        modelInstance.transform.localRotation *= Quaternion.Euler(delta);
        savedLocalRotation = modelInstance.transform.localRotation;
    }

    public void Configure(ARMultiTargetManager newManager, ARPrimitiveModelType newModelType)
    {
        manager = newManager;
        modelType = newModelType;
        EnsureObserver();

        if (manager != null)
        {
            manager.RegisterTarget(this);
        }
    }

    public void SetActiveTarget(bool active)
    {
        isActiveTarget = active;
        SetModelVisible(active && isTracked);
    }

    public void SetRotationEnabled(bool enabled)
    {
        rotateEnabled = enabled;
    }

    public void ApplyColor(Color color, string normalizedHexCode)
    {
        selectedColor = color;
        selectedHexColor = string.IsNullOrWhiteSpace(normalizedHexCode)
            ? ColorUtility.ToHtmlStringRGB(color).Insert(0, "#")
            : normalizedHexCode;

        EnsureModelExists();
        ApplySavedColorToMaterial();
    }

    public void ForceHideModel()
    {
        SetModelVisible(false, false);
    }

    public void ForceShowModelIfTrackedAndActive()
    {
        SetModelVisible(isTracked && isActiveTarget);
    }

    private void HandleTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        ApplyTrackingStatus(targetStatus, true);
    }

    private void SyncTrackingFromObserver()
    {
        if (observerBehaviour == null)
        {
            return;
        }

        ApplyTrackingStatus(observerBehaviour.TargetStatus, false);
    }

    private void ApplyTrackingStatus(TargetStatus targetStatus, bool logChange)
    {
        bool found = IsFoundStatus(targetStatus.Status);

        if (found == isTracked)
        {
            if (!found)
            {
                SetModelVisible(false, false);
            }
            else
            {
                SetModelVisible(isActiveTarget, true);
            }

            return;
        }

        isTracked = found;

        if (found)
        {
            EnsureModelExists();
            modelInstance.transform.localRotation = savedLocalRotation;
            ApplySavedColorToMaterial();
            if (logChange)
            {
                Debug.Log($"Image target found: {TargetName}", this);
            }

            if (manager != null)
            {
                manager.NotifyTargetFound(this);
            }
            else
            {
                SetActiveTarget(true);
                Debug.LogWarning($"{nameof(ImageTargetModelBinding)} on {name} has no manager assigned.", this);
            }
        }
        else
        {
            savedLocalRotation = modelInstance != null ? modelInstance.transform.localRotation : savedLocalRotation;
            SetModelVisible(false, false);
            if (logChange)
            {
                Debug.Log($"Image target lost: {TargetName}", this);
            }

            if (manager != null)
            {
                manager.NotifyTargetLost(this);
            }
        }
    }

    private void EnsureObserver()
    {
        if (observerBehaviour == null)
        {
            observerBehaviour = GetComponent<ObserverBehaviour>();
        }

        if (observerBehaviour == null)
        {
            Debug.LogError($"{nameof(ImageTargetModelBinding)} requires an ObserverBehaviour on {name}.", this);
        }
    }

    private bool IsFoundStatus(Status status)
    {
        return status == Status.TRACKED || (showDuringExtendedTracking && status == Status.EXTENDED_TRACKED);
    }

    private void EnsureModelExists()
    {
        if (modelInstance != null)
        {
            return;
        }

        modelInstance = modelPrefab != null ? Instantiate(modelPrefab) : CreateRuntimePrimitive(modelType);
        modelInstance.name = $"{TargetName}_{modelType}_RuntimeModel";
        modelInstance.transform.SetParent(transform, false);
        modelInstance.transform.localRotation = savedLocalRotation;
        modelInstance.transform.localScale = modelLocalScale;

        modelRenderer = modelInstance.GetComponentInChildren<Renderer>();
        if (modelRenderer == null)
        {
            Debug.LogError($"Runtime model for {TargetName} has no renderer.", this);
            return;
        }

        modelInstance.transform.localPosition = CalculateVisibleLocalPosition();

        Material sourceMaterial = modelRenderer.sharedMaterial;
        materialInstance = sourceMaterial != null ? new Material(sourceMaterial) : new Material(ResolveDefaultShader());
        materialInstance.name = $"{TargetName}_RuntimeMaterial";
        modelRenderer.material = materialInstance;
        ApplySavedColorToMaterial();
        SetModelVisible(false, false);
    }

    private GameObject CreateRuntimePrimitive(ARPrimitiveModelType primitiveType)
    {
        switch (primitiveType)
        {
            case ARPrimitiveModelType.Cylinder:
                return GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            case ARPrimitiveModelType.Cone:
                return CreateConePrimitive();
            case ARPrimitiveModelType.Sphere:
                return GameObject.CreatePrimitive(PrimitiveType.Sphere);
            case ARPrimitiveModelType.Capsule:
                return GameObject.CreatePrimitive(PrimitiveType.Capsule);
            case ARPrimitiveModelType.Cube:
            default:
                return GameObject.CreatePrimitive(PrimitiveType.Cube);
        }
    }

    private GameObject CreateConePrimitive()
    {
        const int segments = 32;
        GameObject cone = new GameObject("Cone");
        MeshFilter meshFilter = cone.AddComponent<MeshFilter>();
        MeshRenderer meshRenderer = cone.AddComponent<MeshRenderer>();
        MeshCollider meshCollider = cone.AddComponent<MeshCollider>();

        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 6];

        vertices[0] = new Vector3(0f, 0.5f, 0f);
        vertices[segments + 1] = new Vector3(0f, -0.5f, 0f);

        for (int i = 0; i < segments; i++)
        {
            float angle = (Mathf.PI * 2f * i) / segments;
            vertices[i + 1] = new Vector3(Mathf.Cos(angle) * 0.5f, -0.5f, Mathf.Sin(angle) * 0.5f);
        }

        int triangleIndex = 0;
        for (int i = 0; i < segments; i++)
        {
            int current = i + 1;
            int next = i == segments - 1 ? 1 : current + 1;

            triangles[triangleIndex++] = 0;
            triangles[triangleIndex++] = next;
            triangles[triangleIndex++] = current;

            triangles[triangleIndex++] = segments + 1;
            triangles[triangleIndex++] = current;
            triangles[triangleIndex++] = next;
        }

        Mesh mesh = new Mesh
        {
            name = "RuntimeConeMesh",
            vertices = vertices,
            triangles = triangles
        };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        meshFilter.sharedMesh = mesh;
        meshCollider.sharedMesh = mesh;
        meshRenderer.sharedMaterial = new Material(ResolveDefaultShader());
        return cone;
    }

    private Shader ResolveDefaultShader()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        return shader;
    }

    private void SetModelVisible(bool visible, bool createIfMissing = true)
    {
        if (modelInstance == null)
        {
            if (!createIfMissing)
            {
                return;
            }

            EnsureModelExists();
        }

        if (modelInstance != null)
        {
            modelInstance.SetActive(visible);

            Renderer[] renderers = modelInstance.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer renderer in renderers)
            {
                renderer.enabled = visible;
            }
        }
    }

    private void ApplySavedColorToMaterial()
    {
        if (materialInstance == null)
        {
            return;
        }

        materialInstance.color = selectedColor;
        if (materialInstance.HasProperty("_BaseColor"))
        {
            materialInstance.SetColor("_BaseColor", selectedColor);
        }
        if (materialInstance.HasProperty("_Color"))
        {
            materialInstance.SetColor("_Color", selectedColor);
        }
    }

    private Vector3 CalculateVisibleLocalPosition()
    {
        if (!autoLiftModelAboveTarget || modelRenderer == null)
        {
            return modelLocalOffset;
        }

        float localHalfHeight = modelRenderer.localBounds.extents.y * Mathf.Abs(modelLocalScale.y);
        return modelLocalOffset + Vector3.up * (localHalfHeight + surfaceGap);
    }

    private void NormalizeAndApplyDefaultColor()
    {
        string normalized = NormalizeHex(defaultHexColor);
        if (ColorUtility.TryParseHtmlString(normalized, out Color parsedColor))
        {
            selectedColor = parsedColor;
            selectedHexColor = normalized;
            return;
        }

        selectedColor = Color.white;
        selectedHexColor = "#FFFFFF";
        Debug.LogWarning($"Invalid default color '{defaultHexColor}' on {name}. Falling back to white.", this);
    }

    private string NormalizeHex(string rawHex)
    {
        if (string.IsNullOrWhiteSpace(rawHex))
        {
            return "#FFFFFF";
        }

        string trimmed = rawHex.Trim();
        if (!trimmed.StartsWith("#"))
        {
            trimmed = "#" + trimmed;
        }

        return trimmed.ToUpperInvariant();
    }
}
