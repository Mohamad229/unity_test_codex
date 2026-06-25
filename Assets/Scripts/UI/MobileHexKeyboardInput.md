# MobileHexKeyboardInput

## What it does
`MobileHexKeyboardInput` is a small Android/mobile keyboard bridge for the custom hex color field. It opens `TouchScreenKeyboard` directly and copies the native keyboard text into the visible TextMeshPro input field every frame while the keyboard is open.

## Attach to
Attach this script to the `Hex_TMP_Input` GameObject that also has `TMP_InputField`.

## Serialized fields
- `inputField`: The visible `TMP_InputField` to update.
- `controlPanel`: The `ARModelControlPanel` that applies the typed hex color.
- `applyWhenKeyboardDone`: If enabled, pressing Done on the mobile keyboard applies the current hex value.

## Important methods
- `Configure(...)`: Assigns the control panel and input field during scene setup.
- `OpenKeyboard()`: Opens the native mobile keyboard with the current hex text.
- `Update()`: Copies `TouchScreenKeyboard.text` into the input field and applies the color when the keyboard is done.

## Events used
Implements `IPointerClickHandler` and `ISelectHandler` so tapping or selecting the field opens the native keyboard.

## Connections
The script writes typed text into `ARModelControlPanel`'s TMP input field. When the keyboard is done, it calls `ARModelControlPanel.ApplyHexInput()`.

## Assumptions and limitations
This is intended for mobile builds where the normal TMP input path opens the keyboard but does not visibly update the field. It limits input to seven characters so both `#RRGGBB` and `RRGGBB` fit.
