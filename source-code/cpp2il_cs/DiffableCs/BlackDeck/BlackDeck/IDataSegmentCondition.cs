namespace BlackDeck;

[NullableContext(1)]
public interface IDataSegmentCondition
{

	public ConditionCompare Operation
	{
		 get { } //Length: 0
	}

	public string Statistic
	{
		 get { } //Length: 0
	}

	public string Value
	{
		 get { } //Length: 0
	}

	public ConditionCompare get_Operation() { }

	public string get_Statistic() { }

	public string get_Value() { }

}

