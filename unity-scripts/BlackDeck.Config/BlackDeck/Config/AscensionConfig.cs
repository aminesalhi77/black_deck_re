using System;

namespace BlackDeck.Config;

[Serializable]
public class AscensionConfig : IConfigAscension
{
	public float StrengthMultiplier;

	public float AccuracyModifier;

	public float SpellBlockModifier;

	public float CritChanceModifier;

	public float CritDamageModifier;

	public float AntiCritChanceModifier;

	public float AntiCritDamageModifier;

	float IConfigAscension.StrengthMultiplier => 0f;

	float IConfigAscension.AccuracyModifier => 0f;

	float IConfigAscension.SpellBlockModifier => 0f;

	float IConfigAscension.CritChanceModifier => 0f;

	float IConfigAscension.CritDamageModifier => 0f;

	float IConfigAscension.AntiCritChanceModifier => 0f;

	float IConfigAscension.AntiCritDamageModifier => 0f;
}
