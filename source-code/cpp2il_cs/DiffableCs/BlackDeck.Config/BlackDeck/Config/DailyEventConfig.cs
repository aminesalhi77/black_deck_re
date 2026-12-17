namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DailyEventConfig : IDailyEventConfig
{
	[SerializeField]
	private string eventID; //Field offset: 0x10
	[SerializeField]
	[Space]
	private int unlockAtRank; //Field offset: 0x18
	[SerializeField]
	[Space]
	private string startDate; //Field offset: 0x20
	[SerializeField]
	private int cycleHrs; //Field offset: 0x28
	[SerializeField]
	private int durationHrs; //Field offset: 0x2C
	[SerializeField]
	[Space]
	private int priority; //Field offset: 0x30
	[SerializeField]
	[Space]
	private bool showInactive; //Field offset: 0x34
	[SerializeField]
	[Space]
	private string localizeKey; //Field offset: 0x38
	[SerializeField]
	[Space]
	private string eventBannerImageID; //Field offset: 0x40
	[SerializeField]
	private string backgroundInGameImageID; //Field offset: 0x48
	[SerializeField]
	private Color subtitleBackColor; //Field offset: 0x50
	[SerializeField]
	[Space]
	private List<String> availableCardTags; //Field offset: 0x60
	[SerializeField]
	private List<ResourceType> eventIcons; //Field offset: 0x68
	[SerializeField]
	private List<ListDeckCardWrapper> enemyCards; //Field offset: 0x70
	[SerializeField]
	private List<DataLootEvent> loot; //Field offset: 0x78
	[SerializeField]
	private List<Int32> recommendPower; //Field offset: 0x80

	public override IReadOnlyList<String> AvailableCardTags
	{
		 get { } //Length: 8
	}

	public override string BackgroundInGameImageID
	{
		 get { } //Length: 8
	}

	public override int CycleHrs
	{
		 get { } //Length: 8
	}

	public override int DurationHrs
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IListDeckCardWrapper> EnemyCards
	{
		 get { } //Length: 8
	}

	public override string EventBannerImageID
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ResourceType> EventIcons
	{
		 get { } //Length: 8
	}

	public override string EventID
	{
		 get { } //Length: 8
	}

	public override string LocalizeKey
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataLootEvent> Loot
	{
		 get { } //Length: 8
	}

	public override int Priority
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Int32> RecommendPower
	{
		 get { } //Length: 8
	}

	public override bool ShowInactive
	{
		 get { } //Length: 8
	}

	public override string StartDate
	{
		 get { } //Length: 8
	}

	public override Color SubtitleBackColor
	{
		 get { } //Length: 12
	}

	public override int UnlockAtRank
	{
		 get { } //Length: 8
	}

	public DailyEventConfig(string eventID, int unlockAtRank, string startDate, int cycleHrs, int durationHrs, int priority, bool showInactive, string localizeKey, string eventBannerImageID, string backgroundInGameImageID, Color subtitleBackColor, List<String> availableCardTags, List<ResourceType> eventIcons, List<ListDeckCardWrapper> enemyCards, List<DataLootEvent> loot, List<Int32> recommendPower) { }

	public override IReadOnlyList<String> get_AvailableCardTags() { }

	public override string get_BackgroundInGameImageID() { }

	public override int get_CycleHrs() { }

	public override int get_DurationHrs() { }

	public override IReadOnlyList<IListDeckCardWrapper> get_EnemyCards() { }

	public override string get_EventBannerImageID() { }

	public override IReadOnlyList<ResourceType> get_EventIcons() { }

	public override string get_EventID() { }

	public override string get_LocalizeKey() { }

	public override IReadOnlyList<IDataLootEvent> get_Loot() { }

	public override int get_Priority() { }

	public override IReadOnlyList<Int32> get_RecommendPower() { }

	public override bool get_ShowInactive() { }

	public override string get_StartDate() { }

	public override Color get_SubtitleBackColor() { }

	public override int get_UnlockAtRank() { }

}

