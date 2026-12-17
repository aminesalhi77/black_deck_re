namespace BlackDeck;

public static class EnumExtensions
{
	public static ConfigEnums.LootMode ToLootMode(this string value)
	{
		return ConfigEnums.LootMode.Amount;
	}

	public static ConfigEnums.ResourceType ToResourceType(this string value)
	{
		return ConfigEnums.ResourceType.Experience;
	}

	public static ConfigEnums.SoundName ToSound(this ConfigEnums.CardParticleEffectsType effectsType)
	{
		return ConfigEnums.SoundName.MusicGame;
	}

	public static bool IsSuppressEffect(this ConfigEnums.AbilityType abilityType)
	{
		return false;
	}

	public static ConfigEnums.ParticleArrowType ToParticleArrowType(this ConfigEnums.AbilityType value, bool isAttack = false)
	{
		return ConfigEnums.ParticleArrowType.None;
	}

	public static ConfigEnums.CardParticleEffectsType ToCardParticleEffects(this ConfigEnums.AbilityType value, bool distribute = false)
	{
		return ConfigEnums.CardParticleEffectsType.None;
	}

	public static int ToCardCount(this ConfigEnums.AttackPattern value)
	{
		return 0;
	}
}
