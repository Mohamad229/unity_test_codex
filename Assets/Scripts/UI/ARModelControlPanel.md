# ARModelControlPanel

## What it does
`ARModelControlPanel` controls the mobile overlay UI for target status, rotation, preset colors, and custom hex colors. It displays only the current active target's saved state.

## Attach to
Attach this script to the UI panel or `AR_UI_Canvas`.

## Serialized fields
- `manager`: Reference to `ARMultiTargetManager`.
- `rotateButton`: Button that toggles active target rotation.
- `colorButton`: Button that opens and closes the color panel.
- `colorPanel`: Container for preset buttons and hex input.
- `applyHexButton`: Button that applies the typed hex value.
- `hexInputField`: Legacy UI input field for custom `#RRGGBB` or `RRGGBB` values.
- `tmpHexInputField`: Preferred TextMeshPro input field for mobile keyboard entry.
- `statusText`: Text label for target, rotation, and color messages.
- `rotateButtonText`: Text label inside the rotate button.
- `colorButtonText`: Text label inside the color button.
- `presetColorOptions`: Preset color button helpers.

## Important methods
- `HandleRotateButtonPressed()`: Toggles rotation through the manager.
- `ToggleColorPanel()`: Shows or hides the color panel.
- `ApplyPresetHexColor(...)`: Validates and applies a preset hex color.
- `ApplyHexInput()`: Validates and applies the custom hex input.
- `SyncWithActiveTarget(...)`: Updates button labels, input value, and status text for the active target.
- `ShowStatus(...)`: Writes a status message safely.

## Events used
Wires Unity UI `Button.onClick` events for rotate, color panel toggle, preset colors, and hex apply. The hex field also applies on submit/end-edit from the mobile keyboard. Listens to `ARMultiTargetManager.ActiveTargetChanged`.

## Connections
The UI calls `ARMultiTargetManager` for all model mutations. It does not store model color or rotation state itself.

## Assumptions and limitations
The script uses built-in `UnityEngine.UI` buttons and a TextMeshPro input field for better mobile typing. Invalid hex values show `Invalid Hex Color` and do not change the active model.
