namespace UnityEngine.UI.Extensions.ColorPicker;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(InputField))]
public class HexColorField : MonoBehaviour
{
	private const string hexRegex = "^#?(?:[0-9a-fA-F]{3,4}){1,2}$"; //Field offset: 0x0
	public ColorPickerControl ColorPicker; //Field offset: 0x20
	public bool displayAlpha; //Field offset: 0x28
	private InputField hexInputField; //Field offset: 0x30

	public HexColorField() { }

	private void Awake() { }

	private string ColorToHex(Color32 color) { }

	public static bool HexToColor(string hex, out Color32 color) { }

	private void OnDestroy() { }

	private void UpdateColor(string newHex) { }

	private void UpdateHex(Color newColor) { }

}

