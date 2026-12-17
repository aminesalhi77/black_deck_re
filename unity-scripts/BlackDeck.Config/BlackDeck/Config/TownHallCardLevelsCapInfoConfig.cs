using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class TownHallCardLevelsCapInfoConfig : IConfigTownHallCardLevelsCap, ISerializationCallbackReceiver
{
	[FromCsv("%EpicCardMaxBonusLevel")]
	[SerializeField]
	private int epicCardMaxBonusLevel;

	[FromCsv("%LegendaryCardMaxBonusLevel")]
	[SerializeField]
	private int legendaryCardMaxBonusLevel;

	private ObscuredInt _epicCardMaxBonusLevel;

	private ObscuredInt _legendaryCardMaxBonusLevel;

	public int EpicCardMaxBonusLevel => 0;

	public int LegendaryCardMaxBonusLevel => 0;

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
