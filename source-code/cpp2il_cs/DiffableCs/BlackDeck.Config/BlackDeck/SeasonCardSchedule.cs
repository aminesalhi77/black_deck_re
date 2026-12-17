namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class SeasonCardSchedule : ISeasonCardSchedule
{
	[SerializeField]
	internal SerializableDictionary<String, SerializedList`1<Int32>> cardIdToWeeksMap; //Field offset: 0x10

	public override SerializableDictionary<String, SerializedList`1<Int32>> CardIdToWeeksMap
	{
		 get { } //Length: 8
	}

	public SeasonCardSchedule() { }

	public override SerializableDictionary<String, SerializedList`1<Int32>> get_CardIdToWeeksMap() { }

	public override Nullable<Int32> GetClosestWeekForCard(string cardId, int currentWeek) { }

}

