using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class RuleBlock : BaseElement
{
	[SerializeField]
	private RectTransform iconRect;

	[SerializeField]
	private RectTransform lineRect;

	[SerializeField]
	private TMP_Text text;

	public void Setup(string localizeKey, int index)
	{
	}
}
