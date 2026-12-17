using BlackDeck.UI;
using TMPro;
using UnityEngine;

namespace BlackDeck;

public class CardRequirementsWindow : BaseWindowWithData<CardRequirementsWindowData>
{
	[SerializeField]
	private SelectCard selectedCard;

	[SerializeField]
	private SelectCard requirementsCard;

	[SerializeField]
	private TextMeshProUGUI description;

	private IDeckCard _selected;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	public void GoUpgradeClick()
	{
	}
}
