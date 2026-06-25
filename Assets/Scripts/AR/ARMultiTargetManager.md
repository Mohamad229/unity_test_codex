# ARMultiTargetManager

## What it does
`ARMultiTargetManager` coordinates active target switching for the AR scene. When a target is found, it becomes active, the previous active model is hidden, and the UI syncs to the new target's own saved state.

## Attach to
Attach this script to a single scene GameObject named `ARMultiTargetManager`.

## Serialized fields
- `controlPanel`: Reference to the `ARModelControlPanel` in the UI.
- `hideInactiveTrackedTargets`: Keeps only the active target model visible when multiple targets are tracked.

## Important methods
- `RegisterTarget(...)`: Adds a binding to the manager's known target list.
- `NotifyTargetFound(...)`: Makes a found target active and hides other target models.
- `NotifyTargetLost(...)`: Hides a lost target and clears active state if needed.
- `ToggleRotationForActiveTarget()`: Toggles rotation only on the active target.
- `ApplyColorToActiveTarget(...)`: Applies color only to the active target.
- `GetActiveTargetState()`: Returns the currently active target binding for UI sync.
- `HasActiveTargetModel()`: Returns whether a tracked active target exists.

## Events used
Raises `ActiveTargetChanged` whenever the active target changes or clears, so the UI can update labels and input values.

## Connections
`ImageTargetModelBinding` instances register with this manager. `ARModelControlPanel` calls this manager for rotation and color changes.

## Assumptions and limitations
The manager stores no global color or rotation state. State remains inside each `ImageTargetModelBinding`, preventing one target from inheriting another target's UI selections.
