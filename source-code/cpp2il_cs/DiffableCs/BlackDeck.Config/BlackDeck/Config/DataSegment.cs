namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DataSegment : IDataSegment
{
	[SerializeField]
	private string id; //Field offset: 0x10
	[SerializeField]
	private List<DataSegmentConditionsGroup> groups; //Field offset: 0x18
	[SerializeField]
	private List<SegmentAction> onSegmetnEnterActions; //Field offset: 0x20
	[SerializeField]
	private List<SegmentAction> onSegmetnLeftActions; //Field offset: 0x28
	[SerializeField]
	private bool isPaymentSegment; //Field offset: 0x30

	public override IReadOnlyList<IDataSegmentConditionsGroup> Groups
	{
		 get { } //Length: 8
	}

	public override string ID
	{
		 get { } //Length: 8
	}

	public override bool IsPaymentSegment
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ISegmentAction> OnSegmetnEnterActions
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ISegmentAction> OnSegmetnLeftActions
	{
		 get { } //Length: 8
	}

	public DataSegment() { }

	public override IReadOnlyList<IDataSegmentConditionsGroup> get_Groups() { }

	public override string get_ID() { }

	public override bool get_IsPaymentSegment() { }

	public override IReadOnlyList<ISegmentAction> get_OnSegmetnEnterActions() { }

	public override IReadOnlyList<ISegmentAction> get_OnSegmetnLeftActions() { }

}

