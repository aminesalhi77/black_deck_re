namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "IdleAbility", menuName = "ScriptableObject/PassiveAbilities/IdleAbility", order = 60)]
internal class AbilityIdleObject : AbilityBaseObject, IConfigAbilityIdle
{
	[Header("Unique")]
	[SerializeField]
	private bool canAttack; //Field offset: 0xE8
	[SerializeField]
	private bool showUI; //Field offset: 0xE9

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override bool CanAttack
	{
		 get { } //Length: 8
	}

	public override bool ShowUI
	{
		 get { } //Length: 8
	}

	public AbilityIdleObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override bool get_CanAttack() { }

	public override bool get_ShowUI() { }

}

