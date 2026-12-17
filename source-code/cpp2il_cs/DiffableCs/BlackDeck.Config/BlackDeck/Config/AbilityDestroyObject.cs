namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DestroyAbility", menuName = "ScriptableObject/PassiveAbilities/DestroyAbility", order = 60)]
internal class AbilityDestroyObject : AbilityBaseObject, IConfigAbilityDestroy
{
	[Header("Unique")]
	[SerializeField]
	private bool exile; //Field offset: 0xE8
	[SerializeField]
	[Space]
	private CardParticleEffectsType abilityFxType; //Field offset: 0xEC

	public override CardParticleEffectsType AbilityFxType
	{
		 get { } //Length: 8
	}

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override bool Exile
	{
		 get { } //Length: 8
	}

	public AbilityDestroyObject() { }

	public override CardParticleEffectsType get_AbilityFxType() { }

	public virtual AbilityType get_AbilityType() { }

	public override bool get_Exile() { }

}

