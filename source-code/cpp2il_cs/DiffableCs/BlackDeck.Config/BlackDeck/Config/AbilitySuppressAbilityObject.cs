namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SuppressAbilityAbility", menuName = "ScriptableObject/PassiveAbilities/SuppressAbilityAbility", order = 60)]
internal class AbilitySuppressAbilityObject : AbilitySuppressEffectObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilitySuppressAbilityObject() { }

	public virtual AbilityType get_AbilityType() { }

}

