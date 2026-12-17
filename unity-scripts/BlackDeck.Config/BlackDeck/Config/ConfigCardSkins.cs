using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

public sealed class ConfigCardSkins : BaseConfig, IConfigCardSkins
{
	[SerializeField]
	private List<ConfigCardSkin> skins;

	[SerializeField]
	private List<ConfigCardSkinUpgradeLevel> rareUpgradeLevels;

	[SerializeField]
	private List<ConfigCardSkinUpgradeLevel> epicUpgradeLevels;

	[SerializeField]
	private List<ConfigCardSkinUpgradeLevel> legendaryUpgradeLevels;

	[SerializeField]
	private string rareSkinColorHex;

	[SerializeField]
	private string epicSkinColorHex;

	[SerializeField]
	private string legendarySkinColorHex;

	[SerializeField]
	private ConfigEnums.ResourceType resetResourceType;

	[SerializeField]
	private int resetResourcePrice;

	[SerializeField]
	private int resourceConversionRate;

	[SerializeField]
	private bool isCardSkinsLocked;

	[SerializeField]
	private int avatarSkinUnlockLevel;

	public IReadOnlyList<IConfigCardSkin> Skins => null;

	public IReadOnlyList<IConfigCardSkinUpgradeLevel> RareUpgradeLevels => null;

	public IReadOnlyList<IConfigCardSkinUpgradeLevel> EpicUpgradeLevels => null;

	public IReadOnlyList<IConfigCardSkinUpgradeLevel> LegendaryUpgradeLevels => null;

	public string RareSkinColorHex => null;

	public string EpicSkinColorHex => null;

	public string LegendarySkinColorHex => null;

	public ConfigEnums.ResourceType ResetResourceType => ConfigEnums.ResourceType.Experience;

	public int ResetResourcePrice => 0;

	public int ResourceConversionRate => 0;

	public bool IsCardSkinsLocked => false;

	public int AvatarSkinUnlockLevel => 0;
}
