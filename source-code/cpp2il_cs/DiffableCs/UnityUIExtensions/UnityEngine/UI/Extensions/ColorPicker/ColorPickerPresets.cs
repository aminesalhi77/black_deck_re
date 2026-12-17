namespace UnityEngine.UI.Extensions.ColorPicker;

[Nullable(0)]
[NullableContext(1)]
public class ColorPickerPresets : MonoBehaviour
{
	[Nullable(0)]
	internal class JsonColor
	{
		public Color32[] colors; //Field offset: 0x10

		public JsonColor() { }

		public Color[] GetColors() { }

		public void SetColors(Color[] colorsIn) { }

	}

	[NullableContext(0)]
	internal enum SaveType
	{
		None = 0,
		PlayerPrefs = 1,
		JsonFile = 2,
	}

	public ColorPickerControl picker; //Field offset: 0x20
	[SerializeField]
	protected GameObject presetPrefab; //Field offset: 0x28
	[SerializeField]
	protected int maxPresets; //Field offset: 0x30
	[SerializeField]
	protected Color[] predefinedPresets; //Field offset: 0x38
	protected List<Color> presets; //Field offset: 0x40
	public Image createPresetImage; //Field offset: 0x48
	public Transform createButton; //Field offset: 0x50
	[SerializeField]
	public SaveType saveMode; //Field offset: 0x58
	[SerializeField]
	protected string playerPrefsKey; //Field offset: 0x60

	public override string JsonFilePath
	{
		 get { } //Length: 144
	}

	public ColorPickerPresets() { }

	protected override void Awake() { }

	protected override void ColorChanged(Color color) { }

	public override void CreatePreset(Color color, bool loading) { }

	public override void CreatePreset(Color color) { }

	public override void CreatePresetButton() { }

	public override string get_JsonFilePath() { }

	protected override void HSVChanged(float h, float s, float v) { }

	public override void LoadPresets(SaveType saveType) { }

	public override void PresetSelect(Image sender) { }

	protected override void Reset() { }

	public override void SavePresets(SaveType saveType) { }

}

