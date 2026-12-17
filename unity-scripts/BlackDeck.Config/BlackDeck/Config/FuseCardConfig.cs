using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class FuseCardConfig : IConfigFuseCard
{
	[FromCsv("FusionID")]
	[SerializeField]
	internal string id;

	[SerializeField]
	[FromCsv("CardID")]
	internal string cardId;

	[SerializeField]
	[FromCsv("FusionType")]
	internal ConfigEnums.FuseType fusionType;

	[SerializeField]
	[FromCsv("MainFusion")]
	internal string mainFusion;

	[SerializeField]
	[FromCsv("FusionLimit")]
	internal int fusionLimit;

	[SerializeField]
	[FromCsv("StartTime")]
	internal SerializableDateTimeUtc startTime;

	[SerializeField]
	[FromCsv("Duration")]
	internal int duration;

	[FromCsv("MinActiveDay")]
	[SerializeField]
	internal int minActiveDay;

	[SerializeField]
	internal List<FusionConfigSlots> resourcesList;

	string IConfigFuseCard.Id => null;

	string IConfigFuseCard.CardId => null;

	ConfigEnums.FuseType IConfigFuseCard.FusionType => ConfigEnums.FuseType.Main;

	string IConfigFuseCard.MainFusion => null;

	int IConfigFuseCard.FusionLimit => 0;

	IReadOnlyList<IConfigFuseResources> IConfigFuseCard.Slots => null;

	public DateTime StartTime => default;

	public DateTime EndTime => default;

	public int MinActiveDay => 0;

	public FuseCardConfig(List<FusionConfigSlots> value)
	{
	}
}
