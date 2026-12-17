namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DataSegmentCondition : IDataSegmentCondition
{
	[SerializeField]
	private ConditionCompare segmentConditionCompare; //Field offset: 0x10
	[SerializeField]
	private string statistic; //Field offset: 0x18
	[SerializeField]
	private string value; //Field offset: 0x20

	public override ConditionCompare Operation
	{
		 get { } //Length: 8
	}

	public override string Statistic
	{
		 get { } //Length: 8
	}

	public override string Value
	{
		 get { } //Length: 8
	}

	public DataSegmentCondition() { }

	public override ConditionCompare get_Operation() { }

	public override string get_Statistic() { }

	public override string get_Value() { }

}

