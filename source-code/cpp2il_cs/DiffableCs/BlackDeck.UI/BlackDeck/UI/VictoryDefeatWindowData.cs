namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class VictoryDefeatWindowData : GuildBossDifficultyWindowData
{
	[CompilerGenerated]
	private bool <IsVictory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelItem> <Items>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Dictionary<String, ICardLevelProgress> <CardProgresses>k__BackingField; //Field offset: 0x30
	public int CupsDelta; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <CardsCount>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly IConfigCampaignStage <StageData>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly long <Damage>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly long <UserDamage>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly bool <IsKilled>k__BackingField; //Field offset: 0x58

	public Dictionary<String, ICardLevelProgress> CardProgresses
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int CardsCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long Damage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsKilled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsVictory
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public IReadOnlyList<IDataModelItem> Items
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IConfigCampaignStage StageData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long UserDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VictoryDefeatWindowData() { }

	public VictoryDefeatWindowData(bool isVictory, IReadOnlyList<IDataModelItem> items, Dictionary<String, ICardLevelProgress> cardProgresses) { }

	public VictoryDefeatWindowData(bool isVictory, IReadOnlyList<IDataModelItem> items, Dictionary<String, ICardLevelProgress> cardProgresses, int cardsCount, IConfigCampaignStage stageData = null) { }

	public VictoryDefeatWindowData(bool isVictory, IReadOnlyList<IDataModelItem> items, int cupsDelta = 0) { }

	public VictoryDefeatWindowData(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig, Dictionary<String, ICardLevelProgress> cardProgresses, long damage, long userDamage, bool isKilled) { }

	[CompilerGenerated]
	public Dictionary<String, ICardLevelProgress> get_CardProgresses() { }

	[CompilerGenerated]
	public int get_CardsCount() { }

	[CompilerGenerated]
	public long get_Damage() { }

	[CompilerGenerated]
	public bool get_IsKilled() { }

	[CompilerGenerated]
	public bool get_IsVictory() { }

	[CompilerGenerated]
	public IReadOnlyList<IDataModelItem> get_Items() { }

	[CompilerGenerated]
	public IConfigCampaignStage get_StageData() { }

	[CompilerGenerated]
	public long get_UserDamage() { }

	[CompilerGenerated]
	protected void set_CardProgresses(Dictionary<String, ICardLevelProgress> value) { }

	[CompilerGenerated]
	protected void set_IsVictory(bool value) { }

}

