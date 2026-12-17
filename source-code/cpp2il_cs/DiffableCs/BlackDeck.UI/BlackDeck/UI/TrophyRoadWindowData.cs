namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TrophyRoadWindowData : WindowData
{
	[CompilerGenerated]
	private readonly string <EventId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IConfigLiveOpsEvent <EventConfig>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IConfigTrophyRoad <TrophyRoadConfig>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Nullable(2)]
	private readonly Action <OnInfoButtonClick>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(2)]
	private readonly Action <OnShopButtonClick>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IConfigLiveOpsEvent <ShopEventConfig>k__BackingField; //Field offset: 0x38

	public IConfigLiveOpsEvent EventConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string EventId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public Action OnInfoButtonClick
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public Action OnShopButtonClick
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public IConfigLiveOpsEvent ShopEventConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IConfigTrophyRoad TrophyRoadConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TrophyRoadWindowData(IConfigLiveOpsEvent eventConfig, Action onInfoButtonClick, Action onShopButtonClick, IConfigLiveOpsEvent shopEventConfig) { }

	[CompilerGenerated]
	public IConfigLiveOpsEvent get_EventConfig() { }

	[CompilerGenerated]
	public string get_EventId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public Action get_OnInfoButtonClick() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public Action get_OnShopButtonClick() { }

	[CompilerGenerated]
	public IConfigLiveOpsEvent get_ShopEventConfig() { }

	[CompilerGenerated]
	public IConfigTrophyRoad get_TrophyRoadConfig() { }

}

