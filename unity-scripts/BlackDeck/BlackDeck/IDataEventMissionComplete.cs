namespace BlackDeck;

public interface IDataEventMissionComplete : IDataEventBase, IEventBase
{
	IDataModelMission Mission { get; }
}
