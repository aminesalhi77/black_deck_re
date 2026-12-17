namespace UnityEngine.UI.Extensions.ColorPicker;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Slider))]
public class ColorSlider : MonoBehaviour
{
	public ColorPickerControl ColorPicker; //Field offset: 0x20
	public ColorValues type; //Field offset: 0x28
	private Slider slider; //Field offset: 0x30
	private bool listen; //Field offset: 0x38

	public ColorSlider() { }

	private void Awake() { }

	private void ColorChanged(Color newColor) { }

	private void HSVChanged(float hue, float saturation, float value) { }

	private void OnDestroy() { }

	private void SliderChanged(float newValue) { }

}

