using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataLootStage : DataLoot, IDataLootStage, IDataLoot, ISerializationCallbackReceiver
{
	[SerializeField]
	private int staminaCost;

	[SerializeField]
	internal DataCardUpgradeAfterBattleConfig cardUpgradeAfterBattle;

	private ObscuredInt _obscuredStaminaCost;

	public int StaminaCost => 0;

	IDataCardUpgradeAfterBattleConfig IDataLootStage.CardUpgradeAfterBattle => null;

	internal DataLootStage(int staminaCost, List<DataLootConfig> loot)
		: base(null)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
