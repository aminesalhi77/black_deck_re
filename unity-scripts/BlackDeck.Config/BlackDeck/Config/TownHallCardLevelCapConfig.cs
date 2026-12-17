using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class TownHallCardLevelCapConfig : IConfigTownHallCardLevelCap, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("CardBonusLevel")]
	private int cardBonusLevel;

	[SerializeField]
	[FromCsv("LevelPointsPrice")]
	private int levelPointsPrice;

	private ObscuredInt _cardBonusLevel;

	private ObscuredInt _levelPointsPrice;

	public int CardBonusLevel => 0;

	public int LevelPointsPrice => 0;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	public bool IsValid()
	{
		return false;
	}
}
