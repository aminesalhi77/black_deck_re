namespace BlackDeck;

[NullableContext(1)]
public interface IEquipmentComparisonResult
{

	public IReadOnlyList<ICardDifference> Differences
	{
		 get { } //Length: 0
	}

	public IDataModelEquipment FirstEquipment
	{
		 get { } //Length: 0
	}

	public IDataModelEquipment SecondEquipment
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ICardDifference> get_Differences() { }

	public IDataModelEquipment get_FirstEquipment() { }

	public IDataModelEquipment get_SecondEquipment() { }

	public ICardDifference GetDifference(CardPropertyType property) { }

	public bool HasDifference(CardPropertyType property) { }

}

