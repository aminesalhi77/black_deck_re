namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "HealAbility", menuName = "ScriptableObject/PassiveAbilities/HealAbility", order = 60)]
internal class AbilityHealObject : AbilityBaseObject, IConfigAbilityHeal
{
	[Header("Unique")]
	[SerializeField]
	private bool isSkipMaxHealthCheck; //Field offset: 0xE8

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override bool IsSkipMaxHealthCheck
	{
		 get { } //Length: 8
	}

	public AbilityHealObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override bool get_IsSkipMaxHealthCheck() { }

	protected virtual void OnValidate() { }

}

