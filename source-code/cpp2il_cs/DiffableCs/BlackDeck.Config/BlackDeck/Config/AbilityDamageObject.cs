namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DamageAbility", menuName = "ScriptableObject/PassiveAbilities/DamageAbility", order = 60)]
internal class AbilityDamageObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityDamageObject() { }

	public virtual AbilityType get_AbilityType() { }

	protected virtual void OnValidate() { }

}

