using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGodsSummonMain : IConfigGodsSummonMain, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("$TopDropFactor")]
	internal float topDropFactor;

	[SerializeField]
	[FromCsv("OverheadExp")]
	internal int overheadExp;

	[SerializeField]
	[FromCsv("GemPrice 1")]
	internal int gemPrice1;

	[FromCsv("GemPrice 10")]
	[SerializeField]
	internal int gemPrice10;

	private ObscuredInt _obscuredGemPrice1;

	private ObscuredInt _obscuredGemPrice10;

	public float TopDropFactor => 0f;

	public int OverheadExp => 0;

	public int GemPrice1 => 0;

	public int GemPrice10 => 0;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
