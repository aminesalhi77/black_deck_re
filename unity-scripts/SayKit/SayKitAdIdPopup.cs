using UnityEngine;
using UnityEngine.UI;

public class SayKitAdIdPopup : MonoBehaviour
{
	private const string HEADER_KEY = "sk_ad_id_header_popup";

	private const string SHARE_BUTTON_KEY = "sk_ad_id_share_button_popup";

	private const string CLOSE_BUTTON_KEY = "sk_ad_id_close_button_popup";

	private static SayKitAdIdPopup _instance;

	[SerializeField]
	private GameObject sayKitAdIdPopupPrefab;

	[SerializeField]
	private Button buttonShare;

	[SerializeField]
	private Button buttonClose;

	[SerializeField]
	private Text headerText;

	[SerializeField]
	private Text buttonShareText;

	[SerializeField]
	private Text buttonCloseText;

	public static SayKitAdIdPopup GetInstance()
	{
		return null;
	}

	public void ShowPopup()
	{
	}

	private void ClosePopup()
	{
	}

	private void SetLocalizedText(Text text, string key)
	{
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}
}
