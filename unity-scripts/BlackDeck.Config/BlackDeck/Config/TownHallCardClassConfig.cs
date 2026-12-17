using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class TownHallCardClassConfig : IConfigTownHallCardClass, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("ClassStrengthBonus")]
	private int classStrengthBonus;

	[SerializeField]
	[FromCsv("ClassPointsPrice")]
	private int classPointsPrice;

	private ObscuredInt _classStrengthBonus;

	private ObscuredInt _classPointsPrice;

	int IConfigTownHallCardClass.ClassStrengthBonus => 0;

	int IConfigTownHallCardClass.ClassPointsPrice => 0;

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
