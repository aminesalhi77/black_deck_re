using System;
using System.Collections.Generic;
using BlackDeck.Config;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck;

[Serializable]
internal class DataPlayerRank : IDataPlayerRank, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("Stamina")]
	private int stamina;

	[SerializeField]
	[FromCsv("Stamina refill")]
	private int staminaRefill;

	[FromCsv("Exp")]
	[SerializeField]
	private int exp;

	[SerializeField]
	[FromCsv("Exp sum")]
	private int expSum;

	[SerializeField]
	[FromCsv("Unit slots")]
	private int unitSlots;

	[FromCsv("Hero slots")]
	[SerializeField]
	private int heroSlots;

	[SerializeField]
	private DataLootConfig progressReward;

	[SerializeField]
	private List<DataLootConfig> rewards;

	private ObscuredInt _obscuredStamina;

	private ObscuredInt _obscuredStaminaRefill;

	private ObscuredInt _obscuredExp;

	private ObscuredInt _obscuredExpSum;

	private ObscuredInt _obscuredUnitSlots;

	private ObscuredInt _obscuredHeroSlots;

	public int Stamina => 0;

	public int StaminaRefill => 0;

	public int Exp => 0;

	public int ExpSum => 0;

	public int UnitSlots => 0;

	public int HeroSlots => 0;

	public IReadOnlyList<IDataLootConfig> Rewards => null;

	public IDataLootConfig ProgressReward => null;

	public DataPlayerRank(DataLootConfig progressReward, List<DataLootConfig> rewards)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
