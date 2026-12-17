namespace BlackDeck;

public interface IDataEventLiveOpsMissionClaim : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public List<String> MissionIds
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public List<String> get_MissionIds() { }

}

