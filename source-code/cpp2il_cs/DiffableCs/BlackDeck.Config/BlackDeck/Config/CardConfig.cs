namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CardData", menuName = "ScriptableObject/CardData", order = 42)]
[Nullable(0)]
[NullableContext(1)]
public class CardConfig : BaseConfig, IConfigCard, IConfigServer
{
	[Header("Card")]
	[SerializeField]
	private bool complete; //Field offset: 0x18
	[Header("Card ID")]
	[SerializeField]
	private string cardName; //Field offset: 0x20
	[SerializeField]
	private string cardImage; //Field offset: 0x28
	[SerializeField]
	private string cardImageUrl; //Field offset: 0x30
	[Header("Card Data")]
	[SerializeField]
	[Space]
	private FractionType fractionType; //Field offset: 0x38
	[SerializeField]
	[Space]
	private RarityType rarityType; //Field offset: 0x3C
	[SerializeField]
	[Space]
	private CardTypes cardType; //Field offset: 0x40
	[SerializeField]
	private AttackTypes attackType; //Field offset: 0x44
	[SerializeField]
	[Space]
	private int attackTargetCount; //Field offset: 0x48
	[SerializeField]
	private AttackPattern attackPattern; //Field offset: 0x4C
	[SerializeField]
	[Space]
	private CardClassType classType; //Field offset: 0x50
	[SerializeField]
	[Space]
	private int powerPoints; //Field offset: 0x54
	[SerializeField]
	[Space]
	private int strength; //Field offset: 0x58
	[SerializeField]
	private float strengthMod; //Field offset: 0x5C
	[SerializeField]
	[Space]
	private float accuracy; //Field offset: 0x60
	[SerializeField]
	private float spellBlock; //Field offset: 0x64
	[SerializeField]
	private float criticalChance; //Field offset: 0x68
	[SerializeField]
	private float criticalDamage; //Field offset: 0x6C
	[SerializeField]
	private float antiCriticalChance; //Field offset: 0x70
	[SerializeField]
	private float antiCriticalDamage; //Field offset: 0x74
	[SerializeField]
	[Space]
	private int maxResurrectionCount; //Field offset: 0x78
	[SerializeField]
	[Space]
	private SerializableDateTimeUtc unlockTime; //Field offset: 0x80
	[SerializeField]
	private SerializableDateTimeUtc newTime; //Field offset: 0x88
	[SerializeField]
	[Space]
	private string sources; //Field offset: 0x90
	[HideInInspector]
	[SerializeField]
	private List<String> tags; //Field offset: 0x98
	[HideInInspector]
	[SerializeField]
	private List<AbilitiesObjects> attackAbility; //Field offset: 0xA0
	[HideInInspector]
	[SerializeField]
	private List<AbilitiesObjects> passiveAbility1; //Field offset: 0xA8
	[HideInInspector]
	[SerializeField]
	private List<AbilitiesObjects> passiveAbility2; //Field offset: 0xB0
	[HideInInspector]
	[SerializeField]
	private List<AbilitiesObjects> leaderAbility; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private List<AscensionConfig> ascensionInfo; //Field offset: 0xC0

	public override float Accuracy
	{
		 get { } //Length: 8
	}

	public override float AntiCriticalChance
	{
		 get { } //Length: 8
	}

	public override float AntiCriticalDamage
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigAscension> AscensionInfo
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IAbilitiesObjects> AttackAbility
	{
		 get { } //Length: 8
	}

	public override AttackPattern AttackPattern
	{
		 get { } //Length: 8
	}

	public override int AttackTargetCount
	{
		 get { } //Length: 8
	}

	public override AttackTypes AttackType
	{
		 get { } //Length: 8
	}

	public override string CardImage
	{
		 get { } //Length: 8
	}

	public override string CardImageUrl
	{
		 get { } //Length: 8
	}

	public override string CardName
	{
		 get { } //Length: 8
	}

	public override CardTypes CardType
	{
		 get { } //Length: 8
	}

	public override CardClassType ClassType
	{
		 get { } //Length: 8
	}

	public override bool Complete
	{
		 get { } //Length: 8
	}

	public override float CriticalChance
	{
		 get { } //Length: 8
	}

	public override float CriticalDamage
	{
		 get { } //Length: 8
	}

	public override FractionType FractionType
	{
		 get { } //Length: 8
	}

	public override string GetLocalizedName
	{
		 get { } //Length: 148
	}

	public override IReadOnlyList<IAbilitiesObjects> LeaderAbility
	{
		 get { } //Length: 8
	}

	public override int MaxResurrectionCount
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IAbilitiesObjects> PassiveAbility1
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IAbilitiesObjects> PassiveAbility2
	{
		 get { } //Length: 8
	}

	public override int PowerPoints
	{
		 get { } //Length: 8
	}

	public override RarityType RarityType
	{
		 get { } //Length: 8
	}

	public override string Sources
	{
		 get { } //Length: 8
	}

	public override float SpellBlock
	{
		 get { } //Length: 8
	}

	public override int Strength
	{
		 get { } //Length: 8
	}

	public override float StrengthMod
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> Tags
	{
		 get { } //Length: 8
	}

	public override DateTime UnlockTime
	{
		 get { } //Length: 28
	}

	public CardConfig() { }

	public override float get_Accuracy() { }

	public override float get_AntiCriticalChance() { }

	public override float get_AntiCriticalDamage() { }

	public override IReadOnlyList<IConfigAscension> get_AscensionInfo() { }

	public override IReadOnlyList<IAbilitiesObjects> get_AttackAbility() { }

	public override AttackPattern get_AttackPattern() { }

	public override int get_AttackTargetCount() { }

	public override AttackTypes get_AttackType() { }

	public override string get_CardImage() { }

	public override string get_CardImageUrl() { }

	public override string get_CardName() { }

	public override CardTypes get_CardType() { }

	public override CardClassType get_ClassType() { }

	public override bool get_Complete() { }

	public override float get_CriticalChance() { }

	public override float get_CriticalDamage() { }

	public override FractionType get_FractionType() { }

	public override string get_GetLocalizedName() { }

	public override IReadOnlyList<IAbilitiesObjects> get_LeaderAbility() { }

	public override int get_MaxResurrectionCount() { }

	public override IReadOnlyList<IAbilitiesObjects> get_PassiveAbility1() { }

	public override IReadOnlyList<IAbilitiesObjects> get_PassiveAbility2() { }

	public override int get_PowerPoints() { }

	public override RarityType get_RarityType() { }

	public override string get_Sources() { }

	public override float get_SpellBlock() { }

	public override int get_Strength() { }

	public override float get_StrengthMod() { }

	public override IReadOnlyList<String> get_Tags() { }

	public override DateTime get_UnlockTime() { }

	public override IAbilitiesObjects GetAbilitiesByLevel(IReadOnlyList<IAbilitiesObjects> abilitiesObjects, int level, int ascension) { }

	public override IReadOnlyList<IAbilitiesObjects> GetAbilitiesBySlot(AbilitySlot slot, IConfig config) { }

	public override JToken GetServerJson() { }

	public override bool IsAvailable(DateTime currentTime) { }

	public override bool IsNew(DateTime currentTime) { }

	private void OnValidate() { }

}

