using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigTraits", menuName = "ScriptableObject/Traits/ConfigTraits", order = 103)]
public class ConfigTraits : BaseConfig, IConfigTraits, IAutoConfigurable
{
	[SerializeField]
	private List<ConfigTraitLevel> epicLevels;

	[SerializeField]
	private List<ConfigTraitLevel> legendaryLevels;

	private IConfigTraits configTraitsImplementation;

	public void UpdateConfig(bool strict)
	{
	}

	public bool IsSupportTraits(IConfigCard card)
	{
		return false;
	}

	public IConfigTraitLevel GetTraitConfig(IConfigCard card, int traitLevelIndex)
	{
		return null;
	}

	public IReadOnlyList<IConfigTraitLevel> GetTraitConfigs(IConfigCard card)
	{
		return null;
	}

	public int TraitLevelMax(IConfigCard card)
	{
		return 0;
	}
}
