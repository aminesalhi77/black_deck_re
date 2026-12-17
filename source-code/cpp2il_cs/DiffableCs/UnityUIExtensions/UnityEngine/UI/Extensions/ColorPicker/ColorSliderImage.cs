namespace UnityEngine.UI.Extensions.ColorPicker;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RawImage))]
public class ColorSliderImage : MonoBehaviour
{
	public ColorPickerControl picker; //Field offset: 0x20
	public ColorValues type; //Field offset: 0x28
	public Direction direction; //Field offset: 0x2C
	private RawImage image; //Field offset: 0x30

	private RectTransform RectTransform
	{
		private get { } //Length: 96
	}

	public ColorSliderImage() { }

	private void Awake() { }

	private void ColorChanged(Color newColor) { }

	private void ColorChanged(float hue, float saturation, float value) { }

	private RectTransform get_RectTransform() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void RegenerateTexture() { }

}

