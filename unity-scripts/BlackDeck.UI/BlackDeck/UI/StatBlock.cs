using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class StatBlock : BaseElement
{
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text valueText;

	[SerializeField]
	private GameObject badState;

	public void Setup(string title, string value, bool isBadState)
	{
	}
}
