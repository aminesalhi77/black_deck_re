using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CodexCardSkinInfoPanel : BaseElement
{
	[SerializeField]
	private CanvasGroup selfCanvasGroup;

	[SerializeField]
	private TMP_Text countText;

	public override void ResetElement()
	{
	}

	public void Setup(int count)
	{
	}
}
