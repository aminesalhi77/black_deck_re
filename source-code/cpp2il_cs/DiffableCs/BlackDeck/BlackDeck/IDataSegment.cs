namespace BlackDeck;

[NullableContext(1)]
public interface IDataSegment
{

	public IReadOnlyList<IDataSegmentConditionsGroup> Groups
	{
		 get { } //Length: 0
	}

	public string ID
	{
		 get { } //Length: 0
	}

	public bool IsPaymentSegment
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ISegmentAction> OnSegmetnEnterActions
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ISegmentAction> OnSegmetnLeftActions
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataSegmentConditionsGroup> get_Groups() { }

	public string get_ID() { }

	public bool get_IsPaymentSegment() { }

	public IReadOnlyList<ISegmentAction> get_OnSegmetnEnterActions() { }

	public IReadOnlyList<ISegmentAction> get_OnSegmetnLeftActions() { }

}

