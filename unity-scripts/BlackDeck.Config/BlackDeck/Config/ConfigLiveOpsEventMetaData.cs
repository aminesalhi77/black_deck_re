using System;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigLiveOpsEventMetaData
{
	[JsonIgnore]
	[SerializeField]
	[FromCsv("%LocalizationKey")]
	internal string localizationKey;

	[SerializeField]
	[FromCsv("ListImage")]
	[JsonIgnore]
	internal string listImage;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("PopupImage")]
	internal string popupImage;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("EventIcon")]
	internal string eventIcon;

	[SerializeField]
	[JsonIgnore]
	[FromCsv("EventPointsIcon")]
	internal string eventPointsIcon;

	[FromCsv("SummonType")]
	[SerializeField]
	[JsonIgnore]
	internal string summonType;

	[SerializeField]
	[JsonIgnore]
	[FromCsv("Counter")]
	internal int counter;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("Multiplier")]
	internal float multiplier;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("MinStage")]
	internal int minStage;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("MinDeckPower")]
	internal int minDeckPower;

	[SerializeField]
	[JsonIgnore]
	[FromCsv("MinArenaLeague")]
	internal DataTypes.Leagues minArenaLeague;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("LeaderboardSize")]
	internal int leaderboardSize;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("BackListImageColor")]
	internal Color backListImageColor;

	[FromCsv("PointsLimitMult")]
	[SerializeField]
	[JsonIgnore]
	internal int pointsLimitMult;

	[FromCsv("Exist6StarsCard")]
	[JsonIgnore]
	[SerializeField]
	internal bool exist6StarsCard;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("ShopEventId")]
	internal string shopEventId;

	[FromCsv("SoftCurrency")]
	[JsonIgnore]
	[SerializeField]
	internal string softCurrency;

	[JsonIgnore]
	[FromCsv("MinActiveDay")]
	[SerializeField]
	internal int minActiveDay;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("MinRank")]
	internal int minRank;

	[HideInInspector]
	[SerializeField]
	[JsonIgnore]
	private string eventId;
}
