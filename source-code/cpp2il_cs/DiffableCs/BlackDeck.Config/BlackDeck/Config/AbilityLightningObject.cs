namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LightningAbility", menuName = "ScriptableObject/PassiveAbilities/LightningAbility", order = 60)]
internal class AbilityLightningObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityLightningObject() { }

	public virtual AbilityType get_AbilityType() { }

}

