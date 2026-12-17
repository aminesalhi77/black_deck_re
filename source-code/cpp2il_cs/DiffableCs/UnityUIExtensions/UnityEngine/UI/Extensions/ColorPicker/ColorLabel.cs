namespace UnityEngine.UI.Extensions.ColorPicker;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Text))]
public class ColorLabel : MonoBehaviour
{
	public ColorPickerControl picker; //Field offset: 0x20
	public ColorValues type; //Field offset: 0x28
	public string prefix; //Field offset: 0x30
	public float minValue; //Field offset: 0x38
	public float maxValue; //Field offset: 0x3C
	public int precision; //Field offset: 0x40
	private Text label; //Field offset: 0x48

	public ColorLabel() { }

	private void Awake() { }

	private void ColorChanged(Color color) { }

	private string ConvertToDisplayString(float value) { }

	private void HSVChanged(float hue, float sateration, float value) { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private void UpdateValue() { }

}

