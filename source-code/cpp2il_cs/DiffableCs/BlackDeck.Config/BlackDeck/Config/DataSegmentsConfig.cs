namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DataSegmentsConfig", menuName = "ScriptableObject/DataSegmentsConfig")]
[Nullable(0)]
[NullableContext(1)]
public class DataSegmentsConfig : BaseConfig, IConfigDataSegments
{
	[SerializeField]
	private List<DataSegment> segments; //Field offset: 0x18

	public override IReadOnlyList<IDataSegment> Segments
	{
		 get { } //Length: 8
	}

	public DataSegmentsConfig() { }

	public override IReadOnlyList<IDataSegment> get_Segments() { }

}

