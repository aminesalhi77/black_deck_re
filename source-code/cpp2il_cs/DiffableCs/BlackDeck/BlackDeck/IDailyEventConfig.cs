namespace BlackDeck;

[NullableContext(1)]
public interface IDailyEventConfig
{

	public IReadOnlyList<String> AvailableCardTags
	{
		 get { } //Length: 0
	}

	public string BackgroundInGameImageID
	{
		 get { } //Length: 0
	}

	public int CycleHrs
	{
		 get { } //Length: 0
	}

	public int DurationHrs
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IListDeckCardWrapper> EnemyCards
	{
		 get { } //Length: 0
	}

	public string EventBannerImageID
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ResourceType> EventIcons
	{
		 get { } //Length: 0
	}

	public string EventID
	{
		 get { } //Length: 0
	}

	public string LocalizeKey
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootEvent> Loot
	{
		 get { } //Length: 0
	}

	public int Priority
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> RecommendPower
	{
		 get { } //Length: 0
	}

	public bool ShowInactive
	{
		 get { } //Length: 0
	}

	public string StartDate
	{
		 get { } //Length: 0
	}

	public Color SubtitleBackColor
	{
		 get { } //Length: 0
	}

	public int UnlockAtRank
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> get_AvailableCardTags() { }

	public string get_BackgroundInGameImageID() { }

	public int get_CycleHrs() { }

	public int get_DurationHrs() { }

	public IReadOnlyList<IListDeckCardWrapper> get_EnemyCards() { }

	public string get_EventBannerImageID() { }

	public IReadOnlyList<ResourceType> get_EventIcons() { }

	public string get_EventID() { }

	public string get_LocalizeKey() { }

	public IReadOnlyList<IDataLootEvent> get_Loot() { }

	public int get_Priority() { }

	public IReadOnlyList<Int32> get_RecommendPower() { }

	public bool get_ShowInactive() { }

	public string get_StartDate() { }

	public Color get_SubtitleBackColor() { }

	public int get_UnlockAtRank() { }

}

