using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class FragmentSummonCardConfig : IFragmentSummonCardConfig, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("%Card")]
	internal string cardId;

	[FromCsv("Rank")]
	[SerializeField]
	internal int rank;

	[FromCsv("ShardPrice")]
	[SerializeField]
	internal int shardPrice;

	[FromCsv("ShardSources")]
	[SerializeField]
	internal string shardSources;

	[FromCsv("IsEmptyShardSources")]
	[SerializeField]
	internal bool isEmptyShardSources;

	[FromCsv("Limit")]
	[SerializeField]
	internal int limit;

	[FromCsv("InRarityPool")]
	[SerializeField]
	internal int inRarityPool;

	[FromCsv("Tradable")]
	[SerializeField]
	internal int tradable;

	private ObscuredInt _obscuredShardPrice;

	string IFragmentSummonCardConfig.CardId => null;

	int IFragmentSummonCardConfig.Rank => 0;

	int IFragmentSummonCardConfig.ShardPrice => 0;

	string IFragmentSummonCardConfig.ShardSources => null;

	bool IFragmentSummonCardConfig.IsEmptyShardSources => false;

	int IFragmentSummonCardConfig.Limit => 0;

	int IFragmentSummonCardConfig.InRarityPool => 0;

	int IFragmentSummonCardConfig.Tradable => 0;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
