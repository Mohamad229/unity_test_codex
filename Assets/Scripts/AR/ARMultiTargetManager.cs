using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class ARMultiTargetManager : MonoBehaviour
{
    [SerializeField] private ARModelControlPanel controlPanel;
    [SerializeField] private bool hideInactiveTrackedTargets = true;

    private readonly List<ImageTargetModelBinding> registeredTargets = new List<ImageTargetModelBinding>();
    private ImageTargetModelBinding activeTarget;

    public event Action<ImageTargetModelBinding> ActiveTargetChanged;

    public ImageTargetModelBinding ActiveTarget => activeTarget;
    public bool HasActiveTarget => activeTarget != null && activeTarget.IsTracked;

    private void Awake()
    {
        if (controlPanel == null)
        {
            controlPanel = FindAnyObjectByType<ARModelControlPanel>();
        }
    }

    private void Start()
    {
        ImageTargetModelBinding[] bindings = FindObjectsByType<ImageTargetModelBinding>(FindObjectsInactive.Include);
        foreach (ImageTargetModelBinding binding in bindings)
        {
            RegisterTarget(binding);
        }

        SyncUI();
    }

    public void Configure(ARModelControlPanel panel)
    {
        controlPanel = panel;
        SyncUI();
    }

    public void RegisterTarget(ImageTargetModelBinding target)
    {
        if (target == null || registeredTargets.Contains(target))
        {
            return;
        }

        registeredTargets.Add(target);
    }

    public void UnregisterTarget(ImageTargetModelBinding target)
    {
        if (target == null)
        {
            return;
        }

        registeredTargets.Remove(target);

        if (activeTarget == target)
        {
            activeTarget = null;
            SyncUI();
        }
    }

    public void NotifyTargetFound(ImageTargetModelBinding target)
    {
        if (target == null)
        {
            return;
        }

        RegisterTarget(target);

        if (activeTarget != null && activeTarget != target)
        {
            activeTarget.SetActiveTarget(false);
            if (hideInactiveTrackedTargets)
            {
                activeTarget.ForceHideModel();
            }
        }

        activeTarget = target;

        foreach (ImageTargetModelBinding registeredTarget in registeredTargets)
        {
            bool shouldBeActive = registeredTarget == activeTarget;
            registeredTarget.SetActiveTarget(shouldBeActive);

            if (!shouldBeActive && hideInactiveTrackedTargets)
            {
                registeredTarget.ForceHideModel();
            }
        }

        Debug.Log($"Active AR target: {activeTarget.TargetName}", activeTarget);
        SyncUI();
    }

    public void NotifyTargetLost(ImageTargetModelBinding target)
    {
        if (target == null)
        {
            return;
        }

        target.SetActiveTarget(false);
        target.ForceHideModel();

        if (activeTarget == target)
        {
            activeTarget = null;
            Debug.Log("No active AR target.", this);
            SyncUI();
            return;
        }

        SyncUI();
    }

    public bool ToggleRotationForActiveTarget()
    {
        if (!HasActiveTarget)
        {
            controlPanel?.ShowStatus("No active target");
            return false;
        }

        bool nextState = !activeTarget.RotateEnabled;
        activeTarget.SetRotationEnabled(nextState);
        SyncUI();
        controlPanel?.ShowStatus(nextState ? "Rotation ON" : "Rotation OFF");
        return nextState;
    }

    public bool ApplyColorToActiveTarget(Color color, string hexCode)
    {
        if (!HasActiveTarget)
        {
            controlPanel?.ShowStatus("No active target");
            return false;
        }

        string normalizedHex = NormalizeHex(hexCode);
        activeTarget.ApplyColor(color, normalizedHex);
        SyncUI();
        controlPanel?.ShowStatus($"Color Applied: {normalizedHex}");
        return true;
    }

    public ImageTargetModelBinding GetActiveTargetState()
    {
        return HasActiveTarget ? activeTarget : null;
    }

    public bool HasActiveTargetModel()
    {
        return HasActiveTarget;
    }

    private void SyncUI()
    {
        if (controlPanel != null)
        {
            controlPanel.SyncWithActiveTarget(activeTarget);
        }

        ActiveTargetChanged?.Invoke(activeTarget);
    }

    private string NormalizeHex(string hexCode)
    {
        if (string.IsNullOrWhiteSpace(hexCode))
        {
            return "#FFFFFF";
        }

        string trimmed = hexCode.Trim();
        if (!trimmed.StartsWith("#"))
        {
            trimmed = "#" + trimmed;
        }

        return trimmed.ToUpperInvariant();
    }
}
