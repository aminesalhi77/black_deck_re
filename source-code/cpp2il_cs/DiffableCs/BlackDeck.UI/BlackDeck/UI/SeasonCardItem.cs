namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SeasonCardItem : CardBaseUI
{
	[Header("SeasonCardItem")]
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0x90
	[SerializeField]
	private SeasonWeekAvailabilityUI seasonWeekAvailabilityUi; //Field offset: 0x98

	public SeasonCardItem() { }

	public virtual void OnCreate() { }

	protected virtual bool RarityFrameVisible() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigCard config, Nullable<Int32> availableWeek, bool isAvailable) { }

}

