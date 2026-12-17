namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SupportPurifyAbility", menuName = "ScriptableObject/PassiveAbilities/SupportPurifyAbility", order = 60)]
internal class AbilitySupportPurify : AbilitySuppressEffectObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilitySupportPurify() { }

	public virtual AbilityType get_AbilityType() { }

}

