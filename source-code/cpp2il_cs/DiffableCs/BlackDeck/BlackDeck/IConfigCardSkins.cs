namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCardSkins
{

	public int AvatarSkinUnlockLevel
	{
		 get { } //Length: 0
	}

	public string EpicSkinColorHex
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCardSkinUpgradeLevel> EpicUpgradeLevels
	{
		 get { } //Length: 0
	}

	public bool IsCardSkinsLocked
	{
		 get { } //Length: 0
	}

	public string LegendarySkinColorHex
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCardSkinUpgradeLevel> LegendaryUpgradeLevels
	{
		 get { } //Length: 0
	}

	public string RareSkinColorHex
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCardSkinUpgradeLevel> RareUpgradeLevels
	{
		 get { } //Length: 0
	}

	public int ResetResourcePrice
	{
		 get { } //Length: 0
	}

	public ResourceType ResetResourceType
	{
		 get { } //Length: 0
	}

	public int ResourceConversionRate
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCardSkin> Skins
	{
		 get { } //Length: 0
	}

	public int get_AvatarSkinUnlockLevel() { }

	public string get_EpicSkinColorHex() { }

	public IReadOnlyList<IConfigCardSkinUpgradeLevel> get_EpicUpgradeLevels() { }

	public bool get_IsCardSkinsLocked() { }

	public string get_LegendarySkinColorHex() { }

	public IReadOnlyList<IConfigCardSkinUpgradeLevel> get_LegendaryUpgradeLevels() { }

	public string get_RareSkinColorHex() { }

	public IReadOnlyList<IConfigCardSkinUpgradeLevel> get_RareUpgradeLevels() { }

	public int get_ResetResourcePrice() { }

	public ResourceType get_ResetResourceType() { }

	public int get_ResourceConversionRate() { }

	public IReadOnlyList<IConfigCardSkin> get_Skins() { }

}

