namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TankArmorAbility", menuName = "ScriptableObject/PassiveAbilities/TankArmorAbility", order = 60)]
internal class AbilityTankArmor : AbilityBaseObject, IConfigAbilityTankArmor
{
	[Header("Unique")]
	[SerializeField]
	internal float armorChance; //Field offset: 0xE8

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override float ArmorChance
	{
		 get { } //Length: 8
	}

	public AbilityTankArmor() { }

	public virtual AbilityType get_AbilityType() { }

	public override float get_ArmorChance() { }

}

