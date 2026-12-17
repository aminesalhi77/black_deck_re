using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LootConfig", menuName = "ScriptableObject/LootConfig", order = 3)]
internal class LootConfig : BaseConfig, IConfigLoot, IAutoConfigurable
{
	[Header("Loot")]
	[SerializeField]
	private List<GameItemGroup> groups;

	public IReadOnlyList<IGameItemGroup> Groups => null;

	public IGameItemGroup GetGroup(string groupId)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
