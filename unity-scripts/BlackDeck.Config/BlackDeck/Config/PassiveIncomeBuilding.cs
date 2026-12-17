using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class PassiveIncomeBuilding : IPassiveIncomeBuilding
{
	[SerializeField]
	[FromCsv("%Buildings")]
	private ConfigEnums.BuildingType type;

	[FromCsv("SlotCount")]
	[SerializeField]
	private int slotCount;

	ConfigEnums.BuildingType IPassiveIncomeBuilding.Type => ConfigEnums.BuildingType.GemMine;

	int IPassiveIncomeBuilding.SlotCount => 0;
}
