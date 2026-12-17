namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "StatEffectAbility", menuName = "ScriptableObject/PassiveAbilities/StatEffectAbility", order = 60)]
internal class AbilityStatEffectObject : AbilityBaseObject, IConfigAbilityStatEffect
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

	public AbilityStatEffectObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override AbilityStatsType get_StatsType() { }

}

