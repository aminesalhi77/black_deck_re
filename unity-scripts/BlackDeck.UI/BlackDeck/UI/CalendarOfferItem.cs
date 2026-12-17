using UnityEngine;

namespace BlackDeck.UI;

public class CalendarOfferItem : OfferItem
{
	[SerializeField]
	private GameObject checkState;

	[SerializeField]
	private GameObject disableState;

	public void Setup(IDataModelItem inItem, bool isCheckState)
	{
	}

	private void SetCheckState(bool isCheckState)
	{
	}
}
