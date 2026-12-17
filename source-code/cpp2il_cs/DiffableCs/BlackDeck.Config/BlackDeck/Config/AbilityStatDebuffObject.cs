namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "StatDebuffAbility", menuName = "ScriptableObject/PassiveAbilities/StatDebuffAbility", order = 60)]
internal class AbilityStatDebuffObject : AbilityBaseObject, IConfigAbilityStatDebuff
{
	[Header("Unique")]
	[SerializeField]
	private AbilityStatsType statsType; //Field offset: 0xE8

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override AbilityStatsType StatsType
	{
		 get { } //Length: 8
	}

	public AbilityStatDebuffObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override AbilityStatsType get_StatsType() { }

}

