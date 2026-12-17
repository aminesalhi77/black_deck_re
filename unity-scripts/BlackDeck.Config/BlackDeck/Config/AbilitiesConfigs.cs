using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AbilitiesConfigs", menuName = "ScriptableObject/AbilitiesConfigs", order = 59)]
internal class AbilitiesConfigs : BaseConfig, IConfigAbilities, IAutoConfigurable
{
	[Header("Special Abilities")]
	[SerializeField]
	private List<AbilityBaseObject> specialAbilities;

	[Header("Foil Ability")]
	[SerializeField]
	private CardAbilityConfig foilAbilityConfig;

	[Header("Class Abilities")]
	[SerializeField]
	private CardAbilityConfig warriorEpicAbilityConfig;

	[SerializeField]
	private CardAbilityConfig warriorLegendaryAbilityConfig;

	[SerializeField]
	[Space]
	private CardAbilityConfig supportEpicAbilityConfig;

	[SerializeField]
	private CardAbilityConfig supportLegendaryAbilityConfig;

	[SerializeField]
	[Space]
	private CardAbilityConfig mageEpicAbilityConfig;

	[SerializeField]
	private CardAbilityConfig mageLegendaryAbilityConfig;

	[Space]
	[SerializeField]
	private CardAbilityConfig rogueEpicAbilityConfig;

	[SerializeField]
	private CardAbilityConfig rogueLegendaryAbilityConfig;

	[Space]
	[SerializeField]
	private CardAbilityConfig tankEpicAbilityConfig;

	[SerializeField]
	private CardAbilityConfig tankLegendaryAbilityConfig;

	private readonly Dictionary<ConfigEnums.SpecialAbilities, IConfigAbilityBase> _specialAbilities;

	private readonly Dictionary<(ConfigEnums.CardClassType, ConfigEnums.RarityType), IConfigCardAbility> _classAbilitiesCache;

	public IConfigCardAbility FoilAbilityConfig => null;

	public IConfigAbilityBase GetSpecialAbilitiesByName(ConfigEnums.SpecialAbilities abilityType)
	{
		return null;
	}

	public IConfigCardAbility GetClassAbilityConfig(ConfigEnums.CardClassType classType, ConfigEnums.RarityType rarityType)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
