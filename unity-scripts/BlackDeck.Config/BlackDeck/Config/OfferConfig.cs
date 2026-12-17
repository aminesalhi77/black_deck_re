using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class OfferConfig : IOfferConfig, IShopItemConfig, ISerializationCallbackReceiver
{
	[FromCsv("Offer ID")]
	[SerializeField]
	private string id;

	[FromCsv("Suffix")]
	[SerializeField]
	private string suffix;

	[FromCsv("Localization")]
	[SerializeField]
	private string localization;

	[FromCsv("OfferType")]
	[SerializeField]
	private DataTypes.OfferType type;

	[FromCsv("OfferDisplayArea")]
	[SerializeField]
	private DataTypes.OfferDisplayArea displayArea;

	[SerializeField]
	[FromCsv("Priority")]
	private int priority;

	[FromCsv("TriggeredBy")]
	[SerializeField]
	private string triggerBy;

	[SerializeField]
	[FromCsv("Segment")]
	private string segment;

	[SerializeField]
	[FromCsv("Weight")]
	private float weight;

	[FromCsv("Stock")]
	[SerializeField]
	private int inStock;

	[FromCsv("PriceType")]
	[SerializeField]
	private DataTypes.CurrencyType priceType;

	[SerializeField]
	[FromCsv("ProductId")]
	private string productId;

	[SerializeField]
	[FromCsv("ResourcePrice")]
	private int resourcePrice;

	[FromCsv("Discount")]
	[SerializeField]
	private float discountValue;

	[FromCsv("DurationMode")]
	[SerializeField]
	private DataTypes.DurationMode durationMode;

	[SerializeField]
	[FromCsv("Duration")]
	private int duration;

	[SerializeField]
	[FromCsv("StartTime")]
	private SerializableDateTimeUtc startTime;

	[FromCsv("EndTime")]
	[SerializeField]
	private SerializableDateTimeUtc endTime;

	[SerializeField]
	[FromCsv("CooldownGroup")]
	private string cooldownGroup;

	[SerializeField]
	[FromCsv("Cooldown")]
	private int cooldown;

	[FromCsv("ShowPopup")]
	[SerializeField]
	private bool showPopup;

	[FromCsv("MenuIconBack")]
	[SerializeField]
	private string menuIconBack;

	[FromCsv("MenuIcon")]
	[SerializeField]
	private string menuIcon;

	[FromCsv("MenuGodFragment")]
	[SerializeField]
	private bool menuGodFragment;

	[FromCsv("Image")]
	[SerializeField]
	private string image;

	[SerializeField]
	[FromCsv("Header")]
	private string headerImage;

	[SerializeField]
	[FromCsv("Color1")]
	private Color color1;

	[SerializeField]
	[FromCsv("Color2")]
	private Color color2;

	[SerializeField]
	[FromCsv("Format")]
	private string format;

	[SerializeField]
	[FromCsv("OfferGroup")]
	private string offerGroup;

	[FromCsv("HeadOffer")]
	[SerializeField]
	private bool headOffer;

	[FromCsv("OfferPosition")]
	[SerializeField]
	private int offerPosition;

	[SerializeField]
	private ConfigEnums.ResourceType _resourceType;

	[SerializeField]
	private List<DataLootConfig> items;

	private ObscuredFloat _obscuredWeight;

	private ObscuredInt _obscuredResourcePrice;

	private ObscuredFloat _obscuredDiscountValue;

	public string Id => null;

	public string Suffix => null;

	public DataTypes.OfferType Type => DataTypes.OfferType.None;

	public DataTypes.OfferDisplayArea DisplayArea => DataTypes.OfferDisplayArea.None;

	public string Segment => null;

	public string TriggerBy => null;

	public float Weight => 0f;

	public int InStock => 0;

	public DataTypes.CurrencyType PriceType => DataTypes.CurrencyType.None;

	public string ProductId => null;

	public int ResourcePrice => 0;

	public float DiscountValue => 0f;

	public DataTypes.DurationMode DurationMode => DataTypes.DurationMode.None;

	public int Duration => 0;

	public DateTime StartTime => default;

	public DateTime EndTime => default;

	public string CooldownGroup => null;

	public int Cooldown => 0;

	public bool ShowPopup => false;

	public string MenuIcon => null;

	public string MenuIconBack => null;

	public bool MenuGodFragment => false;

	public string Image => null;

	public string HeaderImage => null;

	public Color Color1 => default;

	public Color Color2 => default;

	public string Format => null;

	public string OfferGroup => null;

	public bool HeadOffer => false;

	public int OfferPosition => 0;

	public ConfigEnums.ResourceType ResourceType => ConfigEnums.ResourceType.Experience;

	public int Priority => 0;

	public IReadOnlyList<IDataLootConfig> Items => null;

	public string LocalizationKey => null;

	public string TitleKey => null;

	public string TitleDescriptionKey => null;

	public string ShortNameKey => null;

	public bool NotLimitedInTime => false;

	public bool IsFlash => false;

	public bool IsDailyCircle => false;

	public bool IsCalendar => false;

	public bool IsComplex => false;

	public bool IsEventCalendarOffer => false;

	public bool IsBattlePassOffer => false;

	public OfferConfig(List<DataLootConfig> items)
	{
	}

	public OfferConfig Clone()
	{
		return null;
	}

	internal void OverrideDynamicData(OfferDynamicDataConfig dynamicData)
	{
	}

	private string CombineId(string dynamicId, string? staticSuffix, string? instance)
	{
		return null;
	}

	public void AfterParse()
	{
	}

	public bool Validate()
	{
		return false;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
