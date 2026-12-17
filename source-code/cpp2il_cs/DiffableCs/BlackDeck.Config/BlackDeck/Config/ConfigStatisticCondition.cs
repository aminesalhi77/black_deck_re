namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigStatisticCondition : IConfigStatisticCondition
{
	private static readonly Dictionary<String, ConditionCompare> Operators; //Field offset: 0x0
	[SerializeField]
	private string key; //Field offset: 0x10
	[SerializeField]
	private ConditionCompare condition; //Field offset: 0x18
	[SerializeField]
	private int targetValue; //Field offset: 0x1C

	public override ConditionCompare Condition
	{
		 get { } //Length: 8
	}

	public override string Key
	{
		 get { } //Length: 8
	}

	public override int TargetValue
	{
		 get { } //Length: 8
	}

	private static ConfigStatisticCondition() { }

	internal ConfigStatisticCondition() { }

	internal ConfigStatisticCondition(string raw) { }

	public override bool Check(int value) { }

	public override ConditionCompare get_Condition() { }

	public override string get_Key() { }

	public override int get_TargetValue() { }

	private string GetOperator(string raw) { }

}

