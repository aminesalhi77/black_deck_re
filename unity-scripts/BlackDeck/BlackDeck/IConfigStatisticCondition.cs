namespace BlackDeck;

public interface IConfigStatisticCondition
{
	string Key { get; }

	int TargetValue { get; }

	ConfigEnums.ConditionCompare Condition { get; }

	bool Check(int value);
}
