namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureNotifications : IFeature
{

	public void MissionComplete(IDataModelMission mission) { }

	public void ReceiveEventCurrency(string eventId, IReadOnlyList<IDataModelItem> loot) { }

	public void ReceiveEventScore(string eventId, int addedEventScore, SourceData source) { }

}

