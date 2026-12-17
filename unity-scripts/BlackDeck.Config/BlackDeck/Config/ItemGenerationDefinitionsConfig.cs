using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ItemGenerationDefinitions", menuName = "ScriptableObject/Equipment/ItemGenerationDefinitions", order = 101)]
public class ItemGenerationDefinitionsConfig : BaseConfig, IConfigItemGenerationDefinitions, IAutoConfigurable
{
	[SerializeField]
	private List<ItemGenerationDefinitionConfig> _itemGenerationDefinitionConfig;

	public IReadOnlyList<IConfigItemGenerationDefinition> ItemGenerationDefinitionConfig => null;

	public IConfigItemGenerationDefinition Get(string id)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
