namespace BlackDeck;

public interface IConfigAbilityTransformation
{
	ConfigEnums.TransformMode TransformInto { get; }

	IConfigCard TransformationCard { get; }

	ConfigEnums.AbilitySkillsInheritSource SkillsInheritSource { get; }

	bool InheritEffects { get; }

	bool InheritDamage { get; }
}
