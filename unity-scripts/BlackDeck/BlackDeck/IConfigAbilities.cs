namespace BlackDeck;

public interface IConfigAbilities
{
	IConfigCardAbility FoilAbilityConfig { get; }

	IConfigAbilityBase GetSpecialAbilitiesByName(ConfigEnums.SpecialAbilities abilityName);

	IConfigCardAbility GetClassAbilityConfig(ConfigEnums.CardClassType classType, ConfigEnums.RarityType rarityType);
}
