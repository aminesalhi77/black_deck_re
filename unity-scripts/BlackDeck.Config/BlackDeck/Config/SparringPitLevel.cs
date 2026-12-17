using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class SparringPitLevel : ISparringPitLevel
{
	[FromCsv("UpgradePrice")]
	[SerializeField]
	private int upgradePrice;

	[FromCsv("Rank1")]
	[SerializeField]
	private int rank1;

	[SerializeField]
	[FromCsv("Rank2")]
	private int rank2;

	[FromCsv("Rank3")]
	[SerializeField]
	private int rank3;

	[SerializeField]
	[FromCsv("Rank4")]
	private int rank4;

	[SerializeField]
	[FromCsv("Rank5")]
	private int rank5;

	[SerializeField]
	[FromCsv("Rank6")]
	private int rank6;

	int ISparringPitLevel.UpgradePrice => 0;

	public int GetSpeedByRank(int rank)
	{
		return 0;
	}

	public double GetRegenTime(int rank)
	{
		return 0.0;
	}
}
