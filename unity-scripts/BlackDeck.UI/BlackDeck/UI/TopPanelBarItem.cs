using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TopPanelBarItem : BaseElement
{
	[SerializeField]
	private TopBarItem type;

	[SerializeField]
	private TMP_Text countText;

	public TopBarItem Type => TopBarItem.RankBar;

	public void Setup(string countText)
	{
	}
}
