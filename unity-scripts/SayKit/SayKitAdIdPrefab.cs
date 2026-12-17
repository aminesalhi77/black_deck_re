using UnityEngine;
using UnityEngine.UI;

public class SayKitAdIdPrefab : MonoBehaviour
{
	private const string AD_ID_KEY = "sk_ad_id_button";

	[SerializeField]
	private Text adIdButtonText;

	[SerializeField]
	private GameObject adIdButton;

	private void OnEnable()
	{
	}

	private void SetLocalizedText(Text textComponent)
	{
	}

	public void ShowAdIdPopup()
	{
	}
}
