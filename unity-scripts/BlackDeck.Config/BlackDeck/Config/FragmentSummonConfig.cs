using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "FragmentSummonConfig", menuName = "ScriptableObject/FragmentSummon/FragmentSummonConfig", order = 103)]
public class FragmentSummonConfig : BaseConfig, IAutoConfigurable, IFragmentSummonConfig, ISerializationCallbackReceiver
{
	[SerializeField]
	internal List<FragmentSummonCardConfig> fragmentSummon;

	[SerializeField]
	internal List<int> ranksList;

	[SerializeField]
	[Space]
	internal string universalShardSources;

	IReadOnlyList<IFragmentSummonCardConfig> IFragmentSummonConfig.FragmentSummon => null;

	public IReadOnlyList<int> RanksList => null;

	public string UniversalShardSources => null;

	public IFragmentSummonCardConfig Get(string cardId)
	{
		return null;
	}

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
