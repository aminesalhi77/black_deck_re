namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SeasonPromoCardUI : SummonCardUI
{
	[Header("SeasonPromoCardUI")]
	[SerializeField]
	private SeasonWeekAvailabilityUI seasonWeekAvailabilityUi; //Field offset: 0x188

	public SeasonPromoCardUI() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigCard cardItem, Nullable<Int32> availableWeek, bool isAvailable) { }

	protected virtual void SetupAttackPattern(IDeckCard deckCard) { }

	protected virtual void SetupStars(int rarity) { }

}

