using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class StatPanel : MonoBehaviour
{
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text valueText;

	private RectTransform _rectTransform;

	private string _infoLabel;

	private string _infoText;

	private bool _isInfo;

	private void Awake()
	{
	}

	public void Setup(string value, string infoText)
	{
	}

	public void SetupTitleAndValue(string titleString, string value)
	{
	}

	public void ShowInfo()
	{
	}
}
