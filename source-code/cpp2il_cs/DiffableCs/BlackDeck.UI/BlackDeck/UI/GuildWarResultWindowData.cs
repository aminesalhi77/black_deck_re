namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarResultWindowData : WindowData
{
	[CompilerGenerated]
	private readonly IReadOnlyList<IGuildWarDayliReward> <Rewards>k__BackingField; //Field offset: 0x10

	public IReadOnlyList<IGuildWarDayliReward> Rewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GuildWarResultWindowData(IReadOnlyList<IGuildWarDayliReward> rewards) { }

	[CompilerGenerated]
	public IReadOnlyList<IGuildWarDayliReward> get_Rewards() { }

}

