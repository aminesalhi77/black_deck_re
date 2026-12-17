namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
internal class DataPlayerRank : IDataPlayerRank, ISerializationCallbackReceiver
{
	[FromCsv("Stamina")]
	[SerializeField]
	private int stamina; //Field offset: 0x10
	[FromCsv("Stamina refill")]
	[SerializeField]
	private int staminaRefill; //Field offset: 0x14
	[FromCsv("Exp")]
	[SerializeField]
	private int exp; //Field offset: 0x18
	[FromCsv("Exp sum")]
	[SerializeField]
	private int expSum; //Field offset: 0x1C
	[FromCsv("Unit slots")]
	[SerializeField]
	private int unitSlots; //Field offset: 0x20
	[FromCsv("Hero slots")]
	[SerializeField]
	private int heroSlots; //Field offset: 0x24
	[SerializeField]
	private DataLootConfig progressReward; //Field offset: 0x28
	[SerializeField]
	private List<DataLootConfig> rewards; //Field offset: 0x30
	private ObscuredInt _obscuredStamina; //Field offset: 0x38
	private ObscuredInt _obscuredStaminaRefill; //Field offset: 0x4C
	private ObscuredInt _obscuredExp; //Field offset: 0x60
	private ObscuredInt _obscuredExpSum; //Field offset: 0x74
	private ObscuredInt _obscuredUnitSlots; //Field offset: 0x88
	private ObscuredInt _obscuredHeroSlots; //Field offset: 0x9C

	public override int Exp
	{
		 get { } //Length: 48
	}

	public override int ExpSum
	{
		 get { } //Length: 48
	}

	public int HeroSlots
	{
		 get { } //Length: 48
	}

	public override IDataLootConfig ProgressReward
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataLootConfig> Rewards
	{
		 get { } //Length: 8
	}

	public override int Stamina
	{
		 get { } //Length: 48
	}

	public override int StaminaRefill
	{
		 get { } //Length: 48
	}

	public int UnitSlots
	{
		 get { } //Length: 48
	}

	public DataPlayerRank(DataLootConfig progressReward, List<DataLootConfig> rewards) { }

	public override int get_Exp() { }

	public override int get_ExpSum() { }

	public int get_HeroSlots() { }

	public override IDataLootConfig get_ProgressReward() { }

	public override IReadOnlyList<IDataLootConfig> get_Rewards() { }

	public override int get_Stamina() { }

	public override int get_StaminaRefill() { }

	public int get_UnitSlots() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

