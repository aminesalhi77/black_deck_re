namespace BlackDeck;

[NullableContext(1)]
public interface IConfigSeason
{

	public string BackgroundImage
	{
		 get { } //Length: 0
	}

	public Color BackLightColor
	{
		 get { } //Length: 0
	}

	public String[] HubPromoCards
	{
		 get { } //Length: 0
	}

	public String[] NewCards
	{
		 get { } //Length: 0
	}

	public String[] OldPromoCards
	{
		 get { } //Length: 0
	}

	public string ParticlesTag
	{
		 get { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public String[] RelatedEvents
	{
		 get { } //Length: 0
	}

	public ISeasonCardSchedule SeasonCardSchedule
	{
		 get { } //Length: 0
	}

	public string get_BackgroundImage() { }

	public Color get_BackLightColor() { }

	public String[] get_HubPromoCards() { }

	public String[] get_NewCards() { }

	public String[] get_OldPromoCards() { }

	public string get_ParticlesTag() { }

	public String[] get_RelatedEvents() { }

	public ISeasonCardSchedule get_SeasonCardSchedule() { }

	public void SetCardsAvailability(ISeasonCardSchedule schedule) { }

}

