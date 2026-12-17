namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SeasonCardsPanel : BaseElement
{
	[SerializeField]
	private List<SeasonCardItem> items; //Field offset: 0x30
	private Action _onClick; //Field offset: 0x38

	public SeasonCardsPanel() { }

	private List<Int32> GetCenteredIndexes(int cardsCount) { }

	public void OnClick() { }

	public virtual void ResetElement() { }

	public void Setup(IReadOnlyList<IConfigCard> cards, int currentWeek, ISeasonCardSchedule cardSchedule, Action onClick) { }

}

