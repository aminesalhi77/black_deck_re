namespace BlackDeck;

public interface ISegmentAction
{
	ESegmentActionType ActionType { get; }

	string ModifierID { get; }

	string OfferName { get; }

	float WeightModifier { get; }

	int Delay { get; }

	string TriggerID { get; }

	string Statistic { get; }

	int StatisticValue { get; }

	string OfferGroup { get; }
}
