using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class DataAI : IDataAI
{
	[SerializeField]
	private ConfigEnums.AIMode mode;

	[Range(-100f, 100f)]
	[SerializeField]
	private float level;

	[Range(0f, 100f)]
	[SerializeField]
	private float perfectChance;

	[SerializeField]
	[Range(0f, 100f)]
	private float errorChance;

	[SerializeField]
	private float rangedMultiplier;

	[SerializeField]
	private float aggressiveness;

	public ConfigEnums.AIMode Mode => ConfigEnums.AIMode.Random;

	public float Level => 0f;

	public float PerfectChance => 0f;

	public float ErrorChance => 0f;

	public float RangedMultiplier => 0f;

	public float Aggressiveness => 0f;

	public DataAI(ConfigEnums.AIMode mode, float level, float perfectChance, float errorChance)
	{
	}
}
