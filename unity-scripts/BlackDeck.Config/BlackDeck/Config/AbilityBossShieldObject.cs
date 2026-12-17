using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "BossShieldAbility", menuName = "ScriptableObject/PassiveAbilities/BossShieldAbility", order = 60)]
internal class AbilityBossShieldObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	protected override void OnValidate()
	{
	}
}
