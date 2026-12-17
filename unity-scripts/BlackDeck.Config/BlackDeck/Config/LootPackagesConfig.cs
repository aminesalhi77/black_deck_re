using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LootPackages", menuName = "ScriptableObject/LootPackages", order = 3)]
public class LootPackagesConfig : BaseConfig, ILootPackages, IAutoConfigurable
{
	[SerializeField]
	private List<LootPackageConfig> lootPackageConfig;

	private readonly Dictionary<string, ILootPackage> _lootPackageCache;

	public IReadOnlyList<ILootPackage> LootPackageConfigs => null;

	public ILootPackage Get(string id)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
