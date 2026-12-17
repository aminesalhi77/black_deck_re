using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IOfferConfig : IShopItemConfig
{
	string Suffix { get; }

	DataTypes.OfferType Type { get; }

	DataTypes.OfferDisplayArea DisplayArea { get; }

	int Priority { get; }

	string TriggerBy { get; }

	string Segment { get; }

	float Weight { get; }

	int InStock { get; }

	DataTypes.CurrencyType PriceType { get; }

	int ResourcePrice { get; }

	float DiscountValue { get; }

	DataTypes.DurationMode DurationMode { get; }

	int Duration { get; }

	DateTime StartTime { get; }

	DateTime EndTime { get; }

	string CooldownGroup { get; }

	int Cooldown { get; }

	string MenuIconBack { get; }

	string MenuIcon { get; }

	bool MenuGodFragment { get; }

	string Image { get; }

	string HeaderImage { get; }

	Color Color1 { get; }

	Color Color2 { get; }

	string Format { get; }

	bool ShowPopup { get; }

	string OfferGroup { get; }

	bool HeadOffer { get; }

	int OfferPosition { get; }

	ConfigEnums.ResourceType ResourceType { get; }

	IReadOnlyList<IDataLootConfig> Items { get; }

	string LocalizationKey { get; }

	string TitleKey { get; }

	string TitleDescriptionKey { get; }

	string ShortNameKey { get; }

	bool NotLimitedInTime { get; }

	bool IsFlash { get; }

	bool IsDailyCircle { get; }

	bool IsCalendar { get; }

	bool IsComplex { get; }

	bool IsEventCalendarOffer { get; }

	bool IsBattlePassOffer { get; }
}
