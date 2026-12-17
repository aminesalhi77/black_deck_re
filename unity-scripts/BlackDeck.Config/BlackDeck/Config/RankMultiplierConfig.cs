using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class RankMultiplierConfig
{
	[FromCsv("Rank")]
	[SerializeField]
	private int rank;

	[SerializeField]
	[FromCsv("Rank multiplier")]
	private float multiplier;

	public int Rank => 0;

	public float Multiplier => 0f;
}
