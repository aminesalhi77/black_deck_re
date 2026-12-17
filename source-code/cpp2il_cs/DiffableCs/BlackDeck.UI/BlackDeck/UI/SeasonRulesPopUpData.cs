namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SeasonRulesPopUpData : WindowData
{
	[CompilerGenerated]
	private string <SeasonId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IConfigSeason <SeasonConfig>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IConfigTrophyRoad <TrophyRoadConfig>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private IConfigLiveOpsSummon <SummonConfig>k__BackingField; //Field offset: 0x28

	public private IConfigSeason SeasonConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string SeasonId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private IConfigLiveOpsSummon SummonConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private IConfigTrophyRoad TrophyRoadConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public SeasonRulesPopUpData(string seasonId, IConfigSeason seasonConfig, IConfigTrophyRoad trophyRoadConfig, IConfigLiveOpsSummon summonConfig) { }

	[CompilerGenerated]
	public IConfigSeason get_SeasonConfig() { }

	[CompilerGenerated]
	public string get_SeasonId() { }

	[CompilerGenerated]
	public IConfigLiveOpsSummon get_SummonConfig() { }

	[CompilerGenerated]
	public IConfigTrophyRoad get_TrophyRoadConfig() { }

	[CompilerGenerated]
	private void set_SeasonConfig(IConfigSeason value) { }

	[CompilerGenerated]
	private void set_SeasonId(string value) { }

	[CompilerGenerated]
	private void set_SummonConfig(IConfigLiveOpsSummon value) { }

	[CompilerGenerated]
	private void set_TrophyRoadConfig(IConfigTrophyRoad value) { }

}

