namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class OfferConfig : IOfferConfig, IShopItemConfig, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass126_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<DataLootConfig> itemsClone; //Field offset: 0x10

		public <>c__DisplayClass126_0() { }

		internal void <Clone>b__0(DataLootConfig item) { }

	}

	[FromCsv("Offer ID")]
	[SerializeField]
	private string id; //Field offset: 0x10
	[FromCsv("Suffix")]
	[SerializeField]
	private string suffix; //Field offset: 0x18
	[FromCsv("Localization")]
	[SerializeField]
	private string localization; //Field offset: 0x20
	[FromCsv("OfferType")]
	[SerializeField]
	private OfferType type; //Field offset: 0x28
	[FromCsv("OfferDisplayArea")]
	[SerializeField]
	private OfferDisplayArea displayArea; //Field offset: 0x2C
	[FromCsv("Priority")]
	[SerializeField]
	private int priority; //Field offset: 0x30
	[FromCsv("TriggeredBy")]
	[SerializeField]
	private string triggerBy; //Field offset: 0x38
	[FromCsv("Segment")]
	[SerializeField]
	private string segment; //Field offset: 0x40
	[FromCsv("Weight")]
	[SerializeField]
	private float weight; //Field offset: 0x48
	[FromCsv("Stock")]
	[SerializeField]
	private int inStock; //Field offset: 0x4C
	[FromCsv("PriceType")]
	[SerializeField]
	private CurrencyType priceType; //Field offset: 0x50
	[FromCsv("ProductId")]
	[SerializeField]
	private string productId; //Field offset: 0x58
	[FromCsv("ResourcePrice")]
	[SerializeField]
	private int resourcePrice; //Field offset: 0x60
	[FromCsv("Discount")]
	[SerializeField]
	private float discountValue; //Field offset: 0x64
	[FromCsv("DurationMode")]
	[SerializeField]
	private DurationMode durationMode; //Field offset: 0x68
	[FromCsv("Duration")]
	[SerializeField]
	private int duration; //Field offset: 0x6C
	[FromCsv("StartTime")]
	[SerializeField]
	private SerializableDateTimeUtc startTime; //Field offset: 0x70
	[FromCsv("EndTime")]
	[SerializeField]
	private SerializableDateTimeUtc endTime; //Field offset: 0x78
	[FromCsv("CooldownGroup")]
	[SerializeField]
	private string cooldownGroup; //Field offset: 0x80
	[FromCsv("Cooldown")]
	[SerializeField]
	private int cooldown; //Field offset: 0x88
	[FromCsv("ShowPopup")]
	[SerializeField]
	private bool showPopup; //Field offset: 0x8C
	[FromCsv("MenuIconBack")]
	[SerializeField]
	private string menuIconBack; //Field offset: 0x90
	[FromCsv("MenuIcon")]
	[SerializeField]
	private string menuIcon; //Field offset: 0x98
	[FromCsv("MenuGodFragment")]
	[SerializeField]
	private bool menuGodFragment; //Field offset: 0xA0
	[FromCsv("Image")]
	[SerializeField]
	private string image; //Field offset: 0xA8
	[FromCsv("Header")]
	[SerializeField]
	private string headerImage; //Field offset: 0xB0
	[FromCsv("Color1")]
	[SerializeField]
	private Color color1; //Field offset: 0xB8
	[FromCsv("Color2")]
	[SerializeField]
	private Color color2; //Field offset: 0xC8
	[FromCsv("Format")]
	[SerializeField]
	private string format; //Field offset: 0xD8
	[FromCsv("OfferGroup")]
	[SerializeField]
	private string offerGroup; //Field offset: 0xE0
	[FromCsv("HeadOffer")]
	[SerializeField]
	private bool headOffer; //Field offset: 0xE8
	[FromCsv("OfferPosition")]
	[SerializeField]
	private int offerPosition; //Field offset: 0xEC
	[SerializeField]
	private ResourceType _resourceType; //Field offset: 0xF0
	[SerializeField]
	private List<DataLootConfig> items; //Field offset: 0xF8
	private ObscuredFloat _obscuredWeight; //Field offset: 0x100
	private ObscuredInt _obscuredResourcePrice; //Field offset: 0x118
	private ObscuredFloat _obscuredDiscountValue; //Field offset: 0x12C

	public override Color Color1
	{
		 get { } //Length: 12
	}

	public override Color Color2
	{
		 get { } //Length: 12
	}

	public override int Cooldown
	{
		 get { } //Length: 8
	}

	public override string CooldownGroup
	{
		 get { } //Length: 8
	}

	public override float DiscountValue
	{
		 get { } //Length: 52
	}

	public override OfferDisplayArea DisplayArea
	{
		 get { } //Length: 8
	}

	public override int Duration
	{
		 get { } //Length: 8
	}

	public override DurationMode DurationMode
	{
		 get { } //Length: 8
	}

	public override DateTime EndTime
	{
		 get { } //Length: 28
	}

	public override string Format
	{
		 get { } //Length: 8
	}

	public override string HeaderImage
	{
		 get { } //Length: 8
	}

	public override bool HeadOffer
	{
		 get { } //Length: 8
	}

	public override string Id
	{
		 get { } //Length: 8
	}

	public override string Image
	{
		 get { } //Length: 8
	}

	public override int InStock
	{
		 get { } //Length: 8
	}

	public override bool IsBattlePassOffer
	{
		 get { } //Length: 20
	}

	public override bool IsCalendar
	{
		 get { } //Length: 20
	}

	public override bool IsComplex
	{
		 get { } //Length: 40
	}

	public override bool IsDailyCircle
	{
		 get { } //Length: 16
	}

	public override bool IsEventCalendarOffer
	{
		 get { } //Length: 188
	}

	public override bool IsFlash
	{
		 get { } //Length: 16
	}

	public override IReadOnlyList<IDataLootConfig> Items
	{
		 get { } //Length: 8
	}

	public override string LocalizationKey
	{
		 get { } //Length: 8
	}

	public override bool MenuGodFragment
	{
		 get { } //Length: 8
	}

	public override string MenuIcon
	{
		 get { } //Length: 8
	}

	public override string MenuIconBack
	{
		 get { } //Length: 8
	}

	public override bool NotLimitedInTime
	{
		 get { } //Length: 16
	}

	public override string OfferGroup
	{
		 get { } //Length: 8
	}

	public override int OfferPosition
	{
		 get { } //Length: 8
	}

	public override CurrencyType PriceType
	{
		 get { } //Length: 8
	}

	public override int Priority
	{
		 get { } //Length: 8
	}

	public override string ProductId
	{
		 get { } //Length: 8
	}

	public override int ResourcePrice
	{
		 get { } //Length: 52
	}

	public override ResourceType ResourceType
	{
		 get { } //Length: 8
	}

	public override string Segment
	{
		 get { } //Length: 8
	}

	public override string ShortNameKey
	{
		 get { } //Length: 108
	}

	public override bool ShowPopup
	{
		 get { } //Length: 8
	}

	public override DateTime StartTime
	{
		 get { } //Length: 28
	}

	public override string Suffix
	{
		 get { } //Length: 8
	}

	public override string TitleDescriptionKey
	{
		 get { } //Length: 108
	}

	public override string TitleKey
	{
		 get { } //Length: 108
	}

	public override string TriggerBy
	{
		 get { } //Length: 8
	}

	public override OfferType Type
	{
		 get { } //Length: 8
	}

	public override float Weight
	{
		 get { } //Length: 48
	}

	public OfferConfig(List<DataLootConfig> items) { }

	[CompilerGenerated]
	private string <OverrideDynamicData>g__CombineOfferGroup|127_0(string staticOfferGroup, string instance) { }

	public void AfterParse() { }

	public OfferConfig Clone() { }

	private string CombineId(string dynamicId, string staticSuffix, string instance) { }

	public override Color get_Color1() { }

	public override Color get_Color2() { }

	public override int get_Cooldown() { }

	public override string get_CooldownGroup() { }

	public override float get_DiscountValue() { }

	public override OfferDisplayArea get_DisplayArea() { }

	public override int get_Duration() { }

	public override DurationMode get_DurationMode() { }

	public override DateTime get_EndTime() { }

	public override string get_Format() { }

	public override string get_HeaderImage() { }

	public override bool get_HeadOffer() { }

	public override string get_Id() { }

	public override string get_Image() { }

	public override int get_InStock() { }

	public override bool get_IsBattlePassOffer() { }

	public override bool get_IsCalendar() { }

	public override bool get_IsComplex() { }

	public override bool get_IsDailyCircle() { }

	public override bool get_IsEventCalendarOffer() { }

	public override bool get_IsFlash() { }

	public override IReadOnlyList<IDataLootConfig> get_Items() { }

	public override string get_LocalizationKey() { }

	public override bool get_MenuGodFragment() { }

	public override string get_MenuIcon() { }

	public override string get_MenuIconBack() { }

	public override bool get_NotLimitedInTime() { }

	public override string get_OfferGroup() { }

	public override int get_OfferPosition() { }

	public override CurrencyType get_PriceType() { }

	public override int get_Priority() { }

	public override string get_ProductId() { }

	public override int get_ResourcePrice() { }

	public override ResourceType get_ResourceType() { }

	public override string get_Segment() { }

	public override string get_ShortNameKey() { }

	public override bool get_ShowPopup() { }

	public override DateTime get_StartTime() { }

	public override string get_Suffix() { }

	public override string get_TitleDescriptionKey() { }

	public override string get_TitleKey() { }

	public override string get_TriggerBy() { }

	public override OfferType get_Type() { }

	public override float get_Weight() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	internal void OverrideDynamicData(OfferDynamicDataConfig dynamicData) { }

	public bool Validate() { }

}

