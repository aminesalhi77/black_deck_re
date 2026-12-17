using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ItemGenerationWeights", menuName = "ScriptableObject/Equipment/ItemGenerationWeights", order = 101)]
public class ItemGenerationWeightsConfig : BaseConfig, IConfigItemGenerationWeights, IAutoConfigurable
{
	[SerializeField]
	private List<ItemGenerationWeightConfig> itemGenerationWeight;

	public IReadOnlyList<IConfigItemGenerationWeight> ItemGenerationWeight => null;

	public IReadOnlyList<IConfigItemGenerationWeight> Get(string id, ConfigEnums.WeightItemType type)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
