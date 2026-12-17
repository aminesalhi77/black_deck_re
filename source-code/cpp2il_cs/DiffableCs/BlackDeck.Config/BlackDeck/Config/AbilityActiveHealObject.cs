namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ActiveHealAbility", menuName = "ScriptableObject/PassiveAbilities/ActiveHealAbility", order = 60)]
internal class AbilityActiveHealObject : AbilityBaseObject, IConfigAbilityHeal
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

	public AbilityActiveHealObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override bool get_IsSkipMaxHealthCheck() { }

	protected virtual void OnValidate() { }

}

