namespace BlackDeck;

public interface IConfigAbilitySummoning
{
	ConfigEnums.AbilitySummonSource SummonSource { get; }

	IConfigCard SummonCard { get; }

	int SummonCount { get; }

	bool OpponentSide { get; }

	bool AllowDeck { get; }

	ConfigEnums.AbilitySkillsInheritSource SkillsInheritSource { get; }
}
