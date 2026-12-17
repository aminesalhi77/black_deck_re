namespace BlackDeck;

[NullableContext(1)]
public interface IConfigStatisticCondition
{

	public ConditionCompare Condition
	{
		 get { } //Length: 0
	}

	public string Key
	{
		 get { } //Length: 0
	}

	public int TargetValue
	{
		 get { } //Length: 0
	}

	public bool Check(int value) { }

	public ConditionCompare get_Condition() { }

	public string get_Key() { }

	public int get_TargetValue() { }

}

