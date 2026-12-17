using System.Collections.Generic;

namespace BlackDeck;

public interface IDataSegment
{
	string ID { get; }

	IReadOnlyList<IDataSegmentConditionsGroup> Groups { get; }

	IReadOnlyList<ISegmentAction> OnSegmetnEnterActions { get; }

	IReadOnlyList<ISegmentAction> OnSegmetnLeftActions { get; }

	bool IsPaymentSegment { get; }
}
