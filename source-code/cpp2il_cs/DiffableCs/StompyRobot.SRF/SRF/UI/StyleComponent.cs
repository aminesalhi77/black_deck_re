namespace SRF.UI;

[AddComponentMenu("SRF/UI/Style Component")]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public class StyleComponent : SRMonoBehaviour
{
	private Style _activeStyle; //Field offset: 0x30
	private StyleRoot _cachedRoot; //Field offset: 0x38
	private Graphic _graphic; //Field offset: 0x40
	private bool _hasStarted; //Field offset: 0x48
	private Image _image; //Field offset: 0x50
	private Selectable _selectable; //Field offset: 0x58
	[FormerlySerializedAs("StyleKey")]
	[HideInInspector]
	[SerializeField]
	private string _styleKey; //Field offset: 0x60
	public bool IgnoreImage; //Field offset: 0x68

	public string StyleKey
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public StyleComponent() { }

	private void ApplyStyle() { }

	public string get_StyleKey() { }

	private StyleRoot GetStyleRoot() { }

	private void OnEnable() { }

	public void Refresh(bool invalidateCache) { }

	public void set_StyleKey(string value) { }

	private void SRStyleDirty() { }

	private void Start() { }

}

