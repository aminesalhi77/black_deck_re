using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigFoilLevel : IConfigFoilLevel, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("FoilLevel")]
	internal int foilLevel;

	[FromCsv("LegendaryPriceEssence")]
	[Space]
	[SerializeField]
	internal int legendaryPriceEssence;

	[SerializeField]
	[FromCsv("EpicPriceEssence")]
	internal int epicPriceEssence;

	[FromCsv("RarePriceEssence")]
	[SerializeField]
	internal int rarePriceEssence;

	[FromCsv("Power")]
	[SerializeField]
	[Space]
	internal float power;

	[SerializeField]
	[FromCsv("CritChance")]
	internal float criticalChance;

	[SerializeField]
	[FromCsv("CritDamage")]
	internal float criticalDamage;

	private ObscuredInt _obscuredLegendaryPriceEssence;

	private ObscuredInt _obscuredEpicPriceEssence;

	private ObscuredInt _obscuredRarePriceEssence;

	public int FoilLevel => 0;

	public float Power => 0f;

	public float CriticalChance => 0f;

	public float CriticalDamage => 0f;

	public int GetFoilLevelPrice(ConfigEnums.RarityType rarityType)
	{
		return 0;
	}

	public bool IsValid()
	{
		return false;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
