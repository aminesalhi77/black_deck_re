namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SummoningAbility", menuName = "ScriptableObject/PassiveAbilities/SummoningAbility", order = 60)]
[Nullable(0)]
[NullableContext(1)]
internal class AbilitySummoningObject : AbilityBaseObject, IConfigAbilitySummoning
{
	[Header("Inherit")]
	[SerializeField]
	private AbilitySkillsInheritSource skillsInheritSource; //Field offset: 0xE8
	[Header("Unique")]
	[SerializeField]
	private AbilitySummonSource summonSource; //Field offset: 0xEC
	[SerializeField]
	private CardConfig summonCard; //Field offset: 0xF0
	[SerializeField]
	private int summonCount; //Field offset: 0xF8
	[SerializeField]
	private bool opponentSide; //Field offset: 0xFC
	[SerializeField]
	private bool allowDeck; //Field offset: 0xFD

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override bool AllowDeck
	{
		 get { } //Length: 8
	}

	public override bool OpponentSide
	{
		 get { } //Length: 8
	}

	public override AbilitySkillsInheritSource SkillsInheritSource
	{
		 get { } //Length: 8
	}

	public override IConfigCard SummonCard
	{
		 get { } //Length: 8
	}

	public override int SummonCount
	{
		 get { } //Length: 8
	}

	public override AbilitySummonSource SummonSource
	{
		 get { } //Length: 8
	}

	public AbilitySummoningObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override bool get_AllowDeck() { }

	public override bool get_OpponentSide() { }

	public override AbilitySkillsInheritSource get_SkillsInheritSource() { }

	public override IConfigCard get_SummonCard() { }

	public override int get_SummonCount() { }

	public override AbilitySummonSource get_SummonSource() { }

}

