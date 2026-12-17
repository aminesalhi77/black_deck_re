namespace BlackDeck;

[NullableContext(1)]
public interface IDataSegmentConditionsGroup
{

	public IReadOnlyList<IDataSegmentCondition> Conditionsions
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataSegmentCondition> get_Conditionsions() { }

}

