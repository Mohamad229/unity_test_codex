# ImageTargetModelBinding

## What it does
`ImageTargetModelBinding` attaches one runtime model and one independent runtime state to a Vuforia Image Target. It listens to Vuforia tracking changes, creates the configured primitive or prefab model, shows it only while this target is active and tracked, and hides it immediately when tracking is lost.

## Attach to
Attach this script to each Vuforia Image Target GameObject. The GameObject must have an `ObserverBehaviour`, such as `ImageTargetBehaviour`.

## Serialized fields
- `manager`: Reference to the scene `ARMultiTargetManager`.
- `observerBehaviour`: The Vuforia observer on the same GameObject. If empty, the script finds it on the same object.
- `showDuringExtendedTracking`: If enabled, `EXTENDED_TRACKED` keeps the model visible. It is disabled in this scene so models hide as soon as the physical image is no longer directly tracked.
- `modelType`: Runtime primitive to create when no prefab is assigned.
- `modelPrefab`: Optional prefab override for this target.
- `modelLocalOffset`: Local offset above the image plane.
- `modelLocalScale`: Local model scale.
- `autoLiftModelAboveTarget`: Automatically raises the model by its renderer bounds so it sits above the image plane.
- `surfaceGap`: Extra local-space gap above the image surface.
- `rotationSpeed`: Degrees per second on each local axis when rotation is enabled.
- `defaultHexColor`: Initial color for this target before the user applies a color.

## Important methods
- `Configure(...)`: Used by setup code to assign the manager and model type.
- `SetActiveTarget(...)`: Called by the manager to make this target the active target or hide it.
- `SetRotationEnabled(...)`: Saves this target's rotation toggle state.
- `ApplyColor(...)`: Saves and applies this target's color using a material instance.
- `ForceHideModel()`: Hides the target model immediately.
- `HandleTargetStatusChanged(...)`: Vuforia callback for found/lost tracking state.

## Events used
Subscribes to `ObserverBehaviour.OnTargetStatusChanged` and also polls the current `TargetStatus` as a safety backstop. `Status.TRACKED` is treated as found. `Status.EXTENDED_TRACKED` is treated as found only when `showDuringExtendedTracking` is enabled; in this scene it is disabled so models disappear promptly when the physical image is lost.

## Connections
The script notifies `ARMultiTargetManager` when its target is found or lost. The manager decides which target is active, then tells each binding whether to show or hide.

## Assumptions and limitations
The runtime model is parented to the Image Target and uses a per-model material instance. Cone models are generated procedurally because Unity has no built-in cone primitive.
