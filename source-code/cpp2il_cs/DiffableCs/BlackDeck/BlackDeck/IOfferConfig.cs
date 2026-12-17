namespace BlackDeck;

[NullableContext(1)]
public interface IOfferConfig : IShopItemConfig
{

	public Color Color1
	{
		 get { } //Length: 0
	}

	public Color Color2
	{
		 get { } //Length: 0
	}

	public int Cooldown
	{
		 get { } //Length: 0
	}

	public string CooldownGroup
	{
		 get { } //Length: 0
	}

	public float DiscountValue
	{
		 get { } //Length: 0
	}

	public OfferDisplayArea DisplayArea
	{
		 get { } //Length: 0
	}

	public int Duration
	{
		 get { } //Length: 0
	}

	public DurationMode DurationMode
	{
		 get { } //Length: 0
	}

	public DateTime EndTime
	{
		 get { } //Length: 0
	}

	public string Format
	{
		 get { } //Length: 0
	}

	public string HeaderImage
	{
		 get { } //Length: 0
	}

	public bool HeadOffer
	{
		 get { } //Length: 0
	}

	public string Image
	{
		 get { } //Length: 0
	}

	public int InStock
	{
		 get { } //Length: 0
	}

	public bool IsBattlePassOffer
	{
		 get { } //Length: 0
	}

	public bool IsCalendar
	{
		 get { } //Length: 0
	}

	public bool IsComplex
	{
		 get { } //Length: 0
	}

	public bool IsDailyCircle
	{
		 get { } //Length: 0
	}

	public bool IsEventCalendarOffer
	{
		 get { } //Length: 0
	}

	public bool IsFlash
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> Items
	{
		 get { } //Length: 0
	}

	public string LocalizationKey
	{
		 get { } //Length: 0
	}

	public bool MenuGodFragment
	{
		 get { } //Length: 0
	}

	public string MenuIcon
	{
		 get { } //Length: 0
	}

	public string MenuIconBack
	{
		 get { } //Length: 0
	}

	public bool NotLimitedInTime
	{
		 get { } //Length: 0
	}

	public string OfferGroup
	{
		 get { } //Length: 0
	}

	public int OfferPosition
	{
		 get { } //Length: 0
	}

	public CurrencyType PriceType
	{
		 get { } //Length: 0
	}

	public int Priority
	{
		 get { } //Length: 0
	}

	public int ResourcePrice
	{
		 get { } //Length: 0
	}

	public ResourceType ResourceType
	{
		 get { } //Length: 0
	}

	public string Segment
	{
		 get { } //Length: 0
	}

	public string ShortNameKey
	{
		 get { } //Length: 0
	}

	public bool ShowPopup
	{
		 get { } //Length: 0
	}

	public DateTime StartTime
	{
		 get { } //Length: 0
	}

	public string Suffix
	{
		 get { } //Length: 0
	}

	public string TitleDescriptionKey
	{
		 get { } //Length: 0
	}

	public string TitleKey
	{
		 get { } //Length: 0
	}

	public string TriggerBy
	{
		 get { } //Length: 0
	}

	public OfferType Type
	{
		 get { } //Length: 0
	}

	public float Weight
	{
		 get { } //Length: 0
	}

	public Color get_Color1() { }

	public Color get_Color2() { }

	public int get_Cooldown() { }

	public string get_CooldownGroup() { }

	public float get_DiscountValue() { }

	public OfferDisplayArea get_DisplayArea() { }

	public int get_Duration() { }

	public DurationMode get_DurationMode() { }

	public DateTime get_EndTime() { }

	public string get_Format() { }

	public string get_HeaderImage() { }

	public bool get_HeadOffer() { }

	public string get_Image() { }

	public int get_InStock() { }

	public bool get_IsBattlePassOffer() { }

	public bool get_IsCalendar() { }

	public bool get_IsComplex() { }

	public bool get_IsDailyCircle() { }

	public bool get_IsEventCalendarOffer() { }

	public bool get_IsFlash() { }

	public IReadOnlyList<IDataLootConfig> get_Items() { }

	public string get_LocalizationKey() { }

	public bool get_MenuGodFragment() { }

	public string get_MenuIcon() { }

	public string get_MenuIconBack() { }

	public bool get_NotLimitedInTime() { }

	public string get_OfferGroup() { }

	public int get_OfferPosition() { }

	public CurrencyType get_PriceType() { }

	public int get_Priority() { }

	public int get_ResourcePrice() { }

	public ResourceType get_ResourceType() { }

	public string get_Segment() { }

	public string get_ShortNameKey() { }

	public bool get_ShowPopup() { }

	public DateTime get_StartTime() { }

	public string get_Suffix() { }

	public string get_TitleDescriptionKey() { }

	public string get_TitleKey() { }

	public string get_TriggerBy() { }

	public OfferType get_Type() { }

	public float get_Weight() { }

}

