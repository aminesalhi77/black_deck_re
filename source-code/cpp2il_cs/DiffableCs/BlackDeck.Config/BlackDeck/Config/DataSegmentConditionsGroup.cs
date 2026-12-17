namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DataSegmentConditionsGroup : IDataSegmentConditionsGroup
{
	[SerializeField]
	private List<DataSegmentCondition> conditionsions; //Field offset: 0x10

	public override IReadOnlyList<IDataSegmentCondition> Conditionsions
	{
		 get { } //Length: 8
	}

	public DataSegmentConditionsGroup() { }

	public override IReadOnlyList<IDataSegmentCondition> get_Conditionsions() { }

}

