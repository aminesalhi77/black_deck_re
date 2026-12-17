namespace UnityEngine.UI.Extensions.ColorPicker;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public class ColorPickerControl : MonoBehaviour
{
	private float _hue; //Field offset: 0x20
	private float _saturation; //Field offset: 0x24
	private float _brightness; //Field offset: 0x28
	private float _red; //Field offset: 0x2C
	private float _green; //Field offset: 0x30
	private float _blue; //Field offset: 0x34
	private float _alpha; //Field offset: 0x38
	public ColorChangedEvent onValueChanged; //Field offset: 0x40
	public HSVChangedEvent onHSVChanged; //Field offset: 0x48
	[SerializeField]
	private bool hsvSlidersOn; //Field offset: 0x50
	[SerializeField]
	private List<GameObject> hsvSliders; //Field offset: 0x58
	[SerializeField]
	private bool rgbSlidersOn; //Field offset: 0x60
	[SerializeField]
	private List<GameObject> rgbSliders; //Field offset: 0x68
	[SerializeField]
	private GameObject alphaSlider; //Field offset: 0x70

	private float A
	{
		private get { } //Length: 8
		private set { } //Length: 24
	}

	public float B
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public Color CurrentColor
	{
		 get { } //Length: 12
		 set { } //Length: 108
	}

	public float G
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public float H
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public float R
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public float S
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public float V
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public ColorPickerControl() { }

	public void AssignColor(ColorValues type, float value) { }

	private float get_A() { }

	public float get_B() { }

	public Color get_CurrentColor() { }

	public float get_G() { }

	public float get_H() { }

	public float get_R() { }

	public float get_S() { }

	public float get_V() { }

	public float GetValue(ColorValues type) { }

	private void HSVChanged() { }

	private void RGBChanged() { }

	private void SendChangedEvent() { }

	private void set_A(float value) { }

	public void set_B(float value) { }

	public void set_CurrentColor(Color value) { }

	public void set_G(float value) { }

	public void set_H(float value) { }

	public void set_R(float value) { }

	public void set_S(float value) { }

	public void set_V(float value) { }

	public void SetHSVSlidersOn(bool value) { }

	public void SetRGBSlidersOn(bool value) { }

	private void Start() { }

	private void Update() { }

}

