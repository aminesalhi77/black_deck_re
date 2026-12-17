namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "BossShieldAbility", menuName = "ScriptableObject/PassiveAbilities/BossShieldAbility", order = 60)]
internal class AbilityBossShieldObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityBossShieldObject() { }

	public virtual AbilityType get_AbilityType() { }

	protected virtual void OnValidate() { }

}

