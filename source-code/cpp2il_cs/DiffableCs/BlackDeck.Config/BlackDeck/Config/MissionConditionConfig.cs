namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class MissionConditionConfig : IConfigMissionCondition
{
	[SerializeField]
	internal string key; //Field offset: 0x10
	[SerializeField]
	internal ConditionCompare condition; //Field offset: 0x18
	[SerializeField]
	internal int value; //Field offset: 0x1C
	[SerializeField]
	internal string stringValue; //Field offset: 0x20

	private override string BlackDeck.IConfigMissionCondition.Key
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigMissionCondition.StringValue
	{
		private get { } //Length: 8
	}

	public MissionConditionConfig() { }

	public MissionConditionConfig(string conditionRaw) { }

	private override string BlackDeck.IConfigMissionCondition.get_Key() { }

	private override string BlackDeck.IConfigMissionCondition.get_StringValue() { }

	internal int GetValue(string sValue) { }

	internal void SetValue(string sValue) { }

}

