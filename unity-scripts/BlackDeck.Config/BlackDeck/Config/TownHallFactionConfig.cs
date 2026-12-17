using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class TownHallFactionConfig : IConfigTownHallFaction, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("StrengthBonus")]
	private int strength;

	[SerializeField]
	[FromCsv("Cost")]
	private int cost;

	[FromCsv("MedalType")]
	[SerializeField]
	private ConfigEnums.ResourceType resourceType;

	private ObscuredInt _obscuredStrength;

	private ObscuredInt _obscuredCost;

	private ObscuredInt _obscuredResourceType;

	int IConfigTownHallFaction.Strength => 0;

	int IConfigTownHallFaction.Cost => 0;

	ConfigEnums.ResourceType IConfigTownHallFaction.ResourceType => ConfigEnums.ResourceType.Experience;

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
