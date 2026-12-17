using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class DropInfoTextPopUp : InfoPopUp
{
	[Space]
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text tipText;

	public void Setup(string title, string text, RectTransform rect)
	{
	}
}
