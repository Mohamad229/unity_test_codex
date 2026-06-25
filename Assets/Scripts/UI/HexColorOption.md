# HexColorOption

## What it does
`HexColorOption` is a small helper for preset color buttons. It stores a color name and hex code, then asks `ARModelControlPanel` to apply that color when clicked.

## Attach to
Attach this script to each preset color `Button` inside the color panel.

## Serialized fields
- `controlPanel`: The UI panel that applies colors.
- `colorName`: Display name for the preset.
- `hexCode`: Preset color code, such as `#FF0000`.
- `label`: Optional text label inside the button.

## Important methods
- `Configure(...)`: Assigns the panel, label, and hex code during setup.
- `ApplyColor()`: Calls `ARModelControlPanel.ApplyPresetHexColor(...)`.

## Events used
Wires its own `Button.onClick` event to `ApplyColor()`.

## Connections
Preset buttons connect to `ARModelControlPanel`, which validates the hex value and applies it through `ARMultiTargetManager`.

## Assumptions and limitations
The helper does not parse or apply colors directly. All validation and active-target checks stay in `ARModelControlPanel`.
