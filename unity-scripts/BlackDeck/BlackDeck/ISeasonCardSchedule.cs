namespace BlackDeck;

public interface ISeasonCardSchedule
{
	SerializableDictionary<string, SerializedList<int>> CardIdToWeeksMap { get; }

	int? GetClosestWeekForCard(string cardId, int currentWeek);
}
