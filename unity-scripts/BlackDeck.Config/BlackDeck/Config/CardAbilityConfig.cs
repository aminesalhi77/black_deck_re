using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CardAbilityConfig", menuName = "ScriptableObject/CardAbilityConfig", order = 42)]
public class CardAbilityConfig : BaseConfig, IConfigCardAbility
{
	[HideInInspector]
	[SerializeField]
	private List<AbilitiesObjects> abilitiesObjects;

	public IReadOnlyList<IAbilitiesObjects> Abilities => null;
}
