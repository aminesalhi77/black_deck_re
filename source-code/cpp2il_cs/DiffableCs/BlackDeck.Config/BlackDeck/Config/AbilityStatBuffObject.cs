namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "StatBuffAbility", menuName = "ScriptableObject/PassiveAbilities/StatBuffAbility", order = 60)]
internal class AbilityStatBuffObject : AbilityBaseObject, IConfigAbilityStatBuff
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

	public AbilityStatBuffObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override AbilityStatsType get_StatsType() { }

}

