namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCard
{

	public float Accuracy
	{
		 get { } //Length: 0
	}

	public float AntiCriticalChance
	{
		 get { } //Length: 0
	}

	public float AntiCriticalDamage
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigAscension> AscensionInfo
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAbilitiesObjects> AttackAbility
	{
		 get { } //Length: 0
	}

	public AttackPattern AttackPattern
	{
		 get { } //Length: 0
	}

	public int AttackTargetCount
	{
		 get { } //Length: 0
	}

	public AttackTypes AttackType
	{
		 get { } //Length: 0
	}

	public string CardImage
	{
		 get { } //Length: 0
	}

	public string CardImageUrl
	{
		 get { } //Length: 0
	}

	public string CardName
	{
		 get { } //Length: 0
	}

	public CardTypes CardType
	{
		 get { } //Length: 0
	}

	public CardClassType ClassType
	{
		 get { } //Length: 0
	}

	public bool Complete
	{
		 get { } //Length: 0
	}

	public float CriticalChance
	{
		 get { } //Length: 0
	}

	public float CriticalDamage
	{
		 get { } //Length: 0
	}

	public FractionType FractionType
	{
		 get { } //Length: 0
	}

	public string GetLocalizedName
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAbilitiesObjects> LeaderAbility
	{
		 get { } //Length: 0
	}

	public int MaxResurrectionCount
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAbilitiesObjects> PassiveAbility1
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAbilitiesObjects> PassiveAbility2
	{
		 get { } //Length: 0
	}

	public int PowerPoints
	{
		 get { } //Length: 0
	}

	public RarityType RarityType
	{
		 get { } //Length: 0
	}

	public string Sources
	{
		 get { } //Length: 0
	}

	public float SpellBlock
	{
		 get { } //Length: 0
	}

	public int Strength
	{
		 get { } //Length: 0
	}

	public float StrengthMod
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> Tags
	{
		 get { } //Length: 0
	}

	public DateTime UnlockTime
	{
		 get { } //Length: 0
	}

	public float get_Accuracy() { }

	public float get_AntiCriticalChance() { }

	public float get_AntiCriticalDamage() { }

	public IReadOnlyList<IConfigAscension> get_AscensionInfo() { }

	public IReadOnlyList<IAbilitiesObjects> get_AttackAbility() { }

	public AttackPattern get_AttackPattern() { }

	public int get_AttackTargetCount() { }

	public AttackTypes get_AttackType() { }

	public string get_CardImage() { }

	public string get_CardImageUrl() { }

	public string get_CardName() { }

	public CardTypes get_CardType() { }

	public CardClassType get_ClassType() { }

	public bool get_Complete() { }

	public float get_CriticalChance() { }

	public float get_CriticalDamage() { }

	public FractionType get_FractionType() { }

	public string get_GetLocalizedName() { }

	public IReadOnlyList<IAbilitiesObjects> get_LeaderAbility() { }

	public int get_MaxResurrectionCount() { }

	public IReadOnlyList<IAbilitiesObjects> get_PassiveAbility1() { }

	public IReadOnlyList<IAbilitiesObjects> get_PassiveAbility2() { }

	public int get_PowerPoints() { }

	public RarityType get_RarityType() { }

	public string get_Sources() { }

	public float get_SpellBlock() { }

	public int get_Strength() { }

	public float get_StrengthMod() { }

	public IReadOnlyList<String> get_Tags() { }

	public DateTime get_UnlockTime() { }

	public IAbilitiesObjects GetAbilitiesByLevel(IReadOnlyList<IAbilitiesObjects> abilitiesObjects, int level, int ascension) { }

	public IReadOnlyList<IAbilitiesObjects> GetAbilitiesBySlot(AbilitySlot slot, IConfig config) { }

	public bool IsAvailable(DateTime currentTime) { }

	public bool IsNew(DateTime currentTime) { }

}

