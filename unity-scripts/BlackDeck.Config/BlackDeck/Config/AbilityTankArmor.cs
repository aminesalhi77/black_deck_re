using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TankArmorAbility", menuName = "ScriptableObject/PassiveAbilities/TankArmorAbility", order = 60)]
internal class AbilityTankArmor : AbilityBaseObject, IConfigAbilityTankArmor
{
	[Header("Unique")]
	[SerializeField]
	internal float armorChance;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public float ArmorChance => 0f;
}
