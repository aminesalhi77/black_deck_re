using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
	[SerializeField]
	private string LocalizationKey;

	private TextMeshProUGUI _textMeshPro;

	public string Key => null;

	public void Awake()
	{
	}

	public void OnDestroy()
	{
	}

	private void Localize()
	{
	}
}
