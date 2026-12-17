//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SayKitAdIdPopup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static UnityAction <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <ShowPopup>b__11_0() { }

	}

	private const string HEADER_KEY = "sk_ad_id_header_popup"; //Field offset: 0x0
	private const string SHARE_BUTTON_KEY = "sk_ad_id_share_button_popup"; //Field offset: 0x0
	private const string CLOSE_BUTTON_KEY = "sk_ad_id_close_button_popup"; //Field offset: 0x0
	private static SayKitAdIdPopup _instance; //Field offset: 0x0
	[SerializeField]
	private GameObject sayKitAdIdPopupPrefab; //Field offset: 0x20
	[SerializeField]
	private Button buttonShare; //Field offset: 0x28
	[SerializeField]
	private Button buttonClose; //Field offset: 0x30
	[SerializeField]
	private Text headerText; //Field offset: 0x38
	[SerializeField]
	private Text buttonShareText; //Field offset: 0x40
	[SerializeField]
	private Text buttonCloseText; //Field offset: 0x48

	public SayKitAdIdPopup() { }

	private void ClosePopup() { }

	public static SayKitAdIdPopup GetInstance() { }

	private void OnApplicationPause(bool pauseStatus) { }

	private void SetLocalizedText(Text text, string key) { }

	public void ShowPopup() { }

}

