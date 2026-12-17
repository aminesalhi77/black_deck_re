using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class EvolveClassPointsBonus : IEvolveClassPointsBonus, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("%EvolveClassPointsBonus")]
	internal ConfigEnums.RarityType RarityType;

	[FromCsv("Rank2")]
	[SerializeField]
	internal int Rank2;

	[FromCsv("Rank3")]
	[SerializeField]
	internal int Rank3;

	[SerializeField]
	[FromCsv("Rank4")]
	internal int Rank4;

	[FromCsv("Rank5")]
	[SerializeField]
	internal int Rank5;

	[SerializeField]
	[FromCsv("Rank6")]
	internal int Rank6;

	private ObscuredInt _obscuredRarityType;

	private ObscuredInt _obscuredRank2;

	private ObscuredInt _obscuredRank3;

	private ObscuredInt _obscuredRank4;

	private ObscuredInt _obscuredRank5;

	private ObscuredInt _obscuredRank6;

	ConfigEnums.RarityType IEvolveClassPointsBonus.RarityType => ConfigEnums.RarityType.None;

	public int GetBonus(int rank)
	{
		return 0;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
