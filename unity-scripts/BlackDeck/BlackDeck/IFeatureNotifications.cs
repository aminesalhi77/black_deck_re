using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureNotifications : IFeature
{
	void MissionComplete(IDataModelMission mission);

	void ReceiveEventScore(string eventId, int addedEventScore, SourceData source);

	void ReceiveEventCurrency(string eventId, IReadOnlyList<IDataModelItem> loot);
}
