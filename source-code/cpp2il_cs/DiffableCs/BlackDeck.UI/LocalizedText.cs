//Type is in global namespace

[DisallowMultipleComponent]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
	[SerializeField]
	private string LocalizationKey; //Field offset: 0x20
	private TextMeshProUGUI _textMeshPro; //Field offset: 0x28

	public string Key
	{
		 get { } //Length: 8
	}

	public LocalizedText() { }

	public void Awake() { }

	public string get_Key() { }

	private void Localize() { }

	public void OnDestroy() { }

}

