namespace BlackDeck.Data;

public class DataEventLiveOpsMissionClaim : IDataEventLiveOpsMissionClaim, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly List<String> <MissionIds>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override List<String> MissionIds
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventLiveOpsMissionClaim(List<String> ids) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override List<String> get_MissionIds() { }

}

