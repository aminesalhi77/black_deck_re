using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConverterConfig", menuName = "ScriptableObject/Configs/ConverterConfig")]
public class ConverterConfig : BaseConfig, IConfigConverter, IAutoConfigurable, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<int> rarityToSunShardsAmounts;

	[SerializeField]
	private List<int> rarityToSunShardsPrices;

	[SerializeField]
	private List<ConverterItemConfig> items;

	[SerializeField]
	private ConverterRankRarity[] converterRankRarities;

	private List<ObscuredInt> _obscuredRarityToSunShardsAmounts;

	private List<ObscuredInt> _obscuredRarityToSunShardsPrices;

	public string ShardFoodCategory => null;

	public IReadOnlyList<IConfigConverterItem> Items => null;

	public IReadOnlyList<ObscuredInt> RarityToSunShardsAmounts => null;

	public IReadOnlyList<ObscuredInt> RarityToSunShardsPrices => null;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	public void UpdateConfig(bool strict)
	{
	}
}
