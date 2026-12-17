namespace BlackDeck;

[NullableContext(1)]
public interface ISeasonCardSchedule
{

	public SerializableDictionary<String, SerializedList`1<Int32>> CardIdToWeeksMap
	{
		 get { } //Length: 0
	}

	public SerializableDictionary<String, SerializedList`1<Int32>> get_CardIdToWeeksMap() { }

	public Nullable<Int32> GetClosestWeekForCard(string cardId, int currentWeek) { }

}

