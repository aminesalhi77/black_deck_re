namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ModifyAttackPatternAbility", menuName = "ScriptableObject/PassiveAbilities/ModifyAttackPatternAbility", order = 60)]
internal class AbilityModifyAttackPatternObject : AbilityBaseObject, IConfigAbilityModifyAttackPattern
{
	[Header("Unique")]
	[SerializeField]
	private int additionalTargets; //Field offset: 0xE8

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override int AdditionalTargets
	{
		 get { } //Length: 8
	}

	public AbilityModifyAttackPatternObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override int get_AdditionalTargets() { }

}

