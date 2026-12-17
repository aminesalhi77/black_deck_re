//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SayKitAdIdPrefab : MonoBehaviour
{
	private const string AD_ID_KEY = "sk_ad_id_button"; //Field offset: 0x0
	[SerializeField]
	private Text adIdButtonText; //Field offset: 0x20
	[SerializeField]
	private GameObject adIdButton; //Field offset: 0x28

	public SayKitAdIdPrefab() { }

	private void OnEnable() { }

	private void SetLocalizedText(Text textComponent) { }

	public void ShowAdIdPopup() { }

}

