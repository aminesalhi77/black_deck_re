using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace BlackDeck.UI;

public class FeaturedCard : CardFakeUI
{
	[SerializeField]
	private ButtonController button;

	[SerializeField]
	private TMP_Text label;

	public void Setup(UnityAction onTap, string labelText)
	{
	}

	public override void ResetElement()
	{
	}
}
