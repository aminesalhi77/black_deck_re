namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class EnumExtensions
{

	[Extension]
	public static bool IsSuppressEffect(AbilityType abilityType) { }

	[Extension]
	public static int ToCardCount(AttackPattern value) { }

	[Extension]
	public static CardParticleEffectsType ToCardParticleEffects(AbilityType value, bool distribute = false) { }

	[Extension]
	public static LootMode ToLootMode(string value) { }

	[Extension]
	public static ParticleArrowType ToParticleArrowType(AbilityType value, bool isAttack = false) { }

	[Extension]
	public static ResourceType ToResourceType(string value) { }

	[Extension]
	public static SoundName ToSound(CardParticleEffectsType effectsType) { }

}

