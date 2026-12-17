using UnityEngine;

namespace BlackDeck.UI;

public class SeasonPromoCardUI : SummonCardUI
{
	[Header("SeasonPromoCardUI")]
	[SerializeField]
	private SeasonWeekAvailabilityUI seasonWeekAvailabilityUi;

	protected override void SetupStars(int rarity)
	{
	}

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	protected override void SetupAttackPattern(IDeckCard deckCard)
	{
	}

	public void Setup(IConfigCard cardItem, int? availableWeek, bool isAvailable)
	{
	}
}
