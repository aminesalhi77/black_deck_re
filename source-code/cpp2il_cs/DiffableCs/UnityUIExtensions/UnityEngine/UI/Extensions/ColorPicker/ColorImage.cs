namespace UnityEngine.UI.Extensions.ColorPicker;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Image))]
public class ColorImage : MonoBehaviour
{
	public ColorPickerControl picker; //Field offset: 0x20
	private Image image; //Field offset: 0x28

	public ColorImage() { }

	private void Awake() { }

	private void ColorChanged(Color newColor) { }

	private void OnDestroy() { }

}

