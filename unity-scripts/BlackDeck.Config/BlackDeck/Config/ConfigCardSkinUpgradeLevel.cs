using UnityEngine;

namespace BlackDeck.Config;

public sealed class ConfigCardSkinUpgradeLevel : BaseConfig, IConfigCardSkinUpgradeLevel
{
	[SerializeField]
	private int level;

	[SerializeField]
	private int price;

	[SerializeField]
	private ConfigEnums.ResourceType resourceType;

	public int Level => 0;

	public int Price => 0;

	public ConfigEnums.ResourceType ResourceType => ConfigEnums.ResourceType.Experience;
}
