using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class CardSkinStaticParamPanel : BaseElement
{
	[SerializeField]
	private TMP_Text paramNameText;

	[SerializeField]
	private TMP_Text valueText;

	public void Setup(string paramName, string value)
	{
	}

	public override void ResetElement()
	{
	}
}
