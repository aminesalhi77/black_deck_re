using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildFeaturesInfoBlock : BaseElement
{
	[SerializeField]
	private RectTransform iconRect;

	[SerializeField]
	private RectTransform lineRect;

	[Space]
	[SerializeField]
	private TMP_Text text;

	public void Setup(string localizeKey)
	{
	}
}
