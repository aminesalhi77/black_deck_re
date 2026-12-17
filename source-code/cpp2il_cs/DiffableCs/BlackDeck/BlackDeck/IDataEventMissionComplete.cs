namespace BlackDeck;

public interface IDataEventMissionComplete : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public IDataModelMission Mission
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public IDataModelMission get_Mission() { }

}

