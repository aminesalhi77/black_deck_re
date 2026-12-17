namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAbilities
{

	public IConfigCardAbility FoilAbilityConfig
	{
		 get { } //Length: 0
	}

	public IConfigCardAbility get_FoilAbilityConfig() { }

	public IConfigCardAbility GetClassAbilityConfig(CardClassType classType, RarityType rarityType) { }

	public IConfigAbilityBase GetSpecialAbilitiesByName(SpecialAbilities abilityName) { }

}

