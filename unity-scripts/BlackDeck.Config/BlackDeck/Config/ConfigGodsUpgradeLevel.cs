using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGodsUpgradeLevel
{
	[SerializeField]
	[FromCsv("%Level")]
	private int level;

	[SerializeField]
	[FromCsv("Price")]
	private int price;

	[SerializeField]
	[FromCsv("Reward")]
	private int reward;

	[SerializeField]
	[FromCsv("StrengthMultipl")]
	private float strengthMultiplier;

	[SerializeField]
	[FromCsv("GlobalStrengthMultipl")]
	private float globalStrengthMultiplier;

	public int Price => 0;

	public int Reward => 0;

	public float StrengthMultiplier => 0f;

	public float GlobalStrengthMultipl => 0f;
}
