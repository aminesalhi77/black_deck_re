namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class ConfigSubscription : IConfigSubscription, ISerializationCallbackReceiver
{
	[FromCsv("Id")]
	[SerializeField]
	private string id; //Field offset: 0x10
	[FromCsv("Priority")]
	[SerializeField]
	private int priority; //Field offset: 0x18
	[FromCsv("Icon")]
	[SerializeField]
	private string icon; //Field offset: 0x20
	[FromCsv("PurchaseOption1")]
	[SerializeField]
	private string purchaseOption1; //Field offset: 0x28
	[FromCsv("PurchaseOption2")]
	[SerializeField]
	private string purchaseOption2; //Field offset: 0x30
	[FromCsv("IsInstantBattles")]
	[SerializeField]
	private int isInstantBattles; //Field offset: 0x38
	[FromCsv("IsExclusiveAvatar")]
	[SerializeField]
	private int isExclusiveAvatar; //Field offset: 0x3C
	[FromCsv("SkipTicketsPerDay")]
	[SerializeField]
	private int skipTicketsPerDay; //Field offset: 0x40
	[FromCsv("AdTicketsPerDay")]
	[SerializeField]
	private int adTicketsPerDay; //Field offset: 0x44
	[FromCsv("FreeChipFactor")]
	[SerializeField]
	private int freeChipFactor; //Field offset: 0x48
	[FromCsv("CoinsBoost")]
	[SerializeField]
	private float coinsBoost; //Field offset: 0x4C
	[FromCsv("XpBoost")]
	[SerializeField]
	private float xpBoost; //Field offset: 0x50
	[FromCsv("GuildCoinBoost")]
	[SerializeField]
	private float guildCoinBoost; //Field offset: 0x54
	[FromCsv("FragmentRequestsBoost")]
	[SerializeField]
	private float fragmentRequestsBoost; //Field offset: 0x58
	[FromCsv("StaminaRegenerationBoost")]
	[SerializeField]
	private float staminaRegenerationBoost; //Field offset: 0x5C
	[FromCsv("IsPremiumLabel")]
	[SerializeField]
	private int isPremiumLabel; //Field offset: 0x60
	private ObscuredInt _obscuredSkipTicketsPerDay; //Field offset: 0x64
	private ObscuredInt _obscuredAdTicketsPerDay; //Field offset: 0x78
	private ObscuredInt _obscuredFreeChipFactor; //Field offset: 0x8C
	private ObscuredFloat _obscuredCoinsBoost; //Field offset: 0xA0
	private ObscuredFloat _obscuredXpBoost; //Field offset: 0xB8
	private ObscuredFloat _obscuredGuildCoinBoost; //Field offset: 0xD0
	private ObscuredFloat _obscuredFragmentRequestsBoost; //Field offset: 0xE8
	private ObscuredFloat _obscuredStaminaRegenerationBoost; //Field offset: 0x100

	public override int AdTicketsPerDay
	{
		 get { } //Length: 48
	}

	public override float CoinsBoost
	{
		 get { } //Length: 48
	}

	public override float FragmentRequestsBoost
	{
		 get { } //Length: 48
	}

	public override int FreeChipFactor
	{
		 get { } //Length: 48
	}

	public override float GuildCoinBoost
	{
		 get { } //Length: 48
	}

	public override string Icon
	{
		 get { } //Length: 8
	}

	public override string Id
	{
		 get { } //Length: 8
	}

	public override bool IsExclusiveAvatar
	{
		 get { } //Length: 16
	}

	public override bool IsInstantBattles
	{
		 get { } //Length: 16
	}

	public override bool IsPremiumLabel
	{
		 get { } //Length: 16
	}

	public override int Priority
	{
		 get { } //Length: 8
	}

	public override string PurchaseOption1
	{
		 get { } //Length: 8
	}

	public override string PurchaseOption2
	{
		 get { } //Length: 8
	}

	public override int SkipTicketsPerDay
	{
		 get { } //Length: 48
	}

	public override float StaminaRegenerationBoost
	{
		 get { } //Length: 48
	}

	public override float XpBoost
	{
		 get { } //Length: 48
	}

	public ConfigSubscription() { }

	public override int get_AdTicketsPerDay() { }

	public override float get_CoinsBoost() { }

	public override float get_FragmentRequestsBoost() { }

	public override int get_FreeChipFactor() { }

	public override float get_GuildCoinBoost() { }

	public override string get_Icon() { }

	public override string get_Id() { }

	public override bool get_IsExclusiveAvatar() { }

	public override bool get_IsInstantBattles() { }

	public override bool get_IsPremiumLabel() { }

	public override int get_Priority() { }

	public override string get_PurchaseOption1() { }

	public override string get_PurchaseOption2() { }

	public override int get_SkipTicketsPerDay() { }

	public override float get_StaminaRegenerationBoost() { }

	public override float get_XpBoost() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

