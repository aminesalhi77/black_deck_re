namespace BlackDeck;

public interface IDataSegmentCondition
{
	string Statistic { get; }

	ConfigEnums.ConditionCompare Operation { get; }

	string Value { get; }
}
