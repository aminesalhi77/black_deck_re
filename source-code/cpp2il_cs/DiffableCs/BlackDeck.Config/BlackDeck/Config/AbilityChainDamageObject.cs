namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ChainDamage", menuName = "ScriptableObject/PassiveAbilities/ChainDamageAbility", order = 60)]
internal class AbilityChainDamageObject : AbilityBaseObject, IConfigAbilityChainDamage
{
	[Header("Unique")]
	[SerializeField]
	protected int maxBounces; //Field offset: 0xE8

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override int MaxBounces
	{
		 get { } //Length: 8
	}

	public AbilityChainDamageObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override int get_MaxBounces() { }

	protected virtual void OnValidate() { }

}

