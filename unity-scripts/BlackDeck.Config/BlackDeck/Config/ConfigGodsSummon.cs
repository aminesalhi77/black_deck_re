using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGodsSummon", menuName = "ScriptableObject/ConfigGodsSummon")]
public class ConfigGodsSummon : BaseConfig, IConfigGodsSummon, IAutoConfigurable
{
	[SerializeField]
	private ConfigGodsSummonMain main;

	[SerializeField]
	private List<ConfigGodsSummonDropType> dropTypes;

	[SerializeField]
	private List<ConfigGodsSummonItem> existItems;

	[SerializeField]
	private List<ConfigGodsSummonItem> notExistItems;

	public IConfigGodsSummonMain Main => null;

	public IReadOnlyList<IConfigGodsSummonDropType> DropTypes => null;

	public IReadOnlyList<IConfigGodsSummonItem> ExistItems => null;

	public IReadOnlyList<IConfigGodsSummonItem> NotExistItems => null;

	public IConfigGodsSummonItem GetRandomItem(IReadOnlyList<IConfigGodsSummonItem> items, IReadOnlyList<string> topPowerIds, IGameRandom random)
	{
		return null;
	}

	public int GetRandomAmountFromItem(IConfigGodsSummonItem item, IGameRandom random)
	{
		return 0;
	}

	public IReadOnlyList<(int, float)> GetWeightsRate(IReadOnlyList<IConfigGodsSummonWeight> weights)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
