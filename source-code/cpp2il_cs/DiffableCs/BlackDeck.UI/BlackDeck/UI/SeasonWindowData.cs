namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SeasonWindowData : WindowData
{
	public IAssets Assets; //Field offset: 0x10
	public ILocalization Localization; //Field offset: 0x18
	public IFeatureSeason FeatureSeason; //Field offset: 0x20
	public IFeatureLiveOps FeatureLiveOps; //Field offset: 0x28
	public IModuleConfigCards CardConfig; //Field offset: 0x30
	public IConfigMain ConfigMain; //Field offset: 0x38
	public ISeasonCardSchedule SeasonCardSchedule; //Field offset: 0x40
	public int CurrentWeek; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <EventId>k__BackingField; //Field offset: 0x50
	public String[] NewCards; //Field offset: 0x58
	public String[] OldPromoCards; //Field offset: 0x60
	[CompilerGenerated]
	private string <BgImage>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(2)]
	private readonly Action <OnStartSeasonButtonClick>k__BackingField; //Field offset: 0x70

	public string BgImage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string EventId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public Action OnStartSeasonButtonClick
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public SeasonWindowData(string eventId, IConfigSeason seasonConfig, IAssets assets, ILocalization localization, IModuleConfigCards cardConfig, IConfigMain configMain, IFeatureSeason featureSeason, IFeatureLiveOps featureLiveOps, ISeasonCardSchedule seasonCardSchedule, int currentWeek, Action onStartSeasonButtonClick = null) { }

	[CompilerGenerated]
	public string get_BgImage() { }

	[CompilerGenerated]
	public string get_EventId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public Action get_OnStartSeasonButtonClick() { }

	[CompilerGenerated]
	public void set_BgImage(string value) { }

}

