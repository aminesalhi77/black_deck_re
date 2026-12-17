using UnityEngine;

namespace BlackDeck.UI;

public class InfoElement : MonoBehaviour
{
	[SerializeField]
	private string infoKeyString;

	[SerializeField]
	private RectTransform rectTransform;

	protected string InfoLabel;

	protected string InfoText;

	private void Awake()
	{
	}

	public void Setup(string infoText)
	{
	}

	public void ShowInfo()
	{
	}

	protected virtual string GetInfoText()
	{
		return null;
	}
}
