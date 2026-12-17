using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DestroyAbility", menuName = "ScriptableObject/PassiveAbilities/DestroyAbility", order = 60)]
internal class AbilityDestroyObject : AbilityBaseObject, IConfigAbilityDestroy
{
	[SerializeField]
	[Header("Unique")]
	private bool exile;

	[SerializeField]
	[Space]
	private ConfigEnums.CardParticleEffectsType abilityFxType;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public bool Exile => false;

	public ConfigEnums.CardParticleEffectsType AbilityFxType => ConfigEnums.CardParticleEffectsType.None;
}
