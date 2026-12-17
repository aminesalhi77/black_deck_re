namespace BlackDeck;

public interface IConfigAscension
{
	float StrengthMultiplier { get; }

	float AccuracyModifier { get; }

	float SpellBlockModifier { get; }

	float CritChanceModifier { get; }

	float CritDamageModifier { get; }

	float AntiCritChanceModifier { get; }

	float AntiCritDamageModifier { get; }
}
