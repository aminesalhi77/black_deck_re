namespace BlackDeck.Data;

public class DataEventMissionComplete : IDataEventMissionComplete, IDataEventBase, IEventBase
{
	public IDataModelMission Mission { get; }

	public DataEventMissionComplete(IDataModelMission mission)
	{
	}
}
