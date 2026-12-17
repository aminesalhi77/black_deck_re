namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public sealed class ConfigCardSkins : BaseConfig, IConfigCardSkins
{
	[SerializeField]
	private List<ConfigCardSkin> skins; //Field offset: 0x18
	[SerializeField]
	private List<ConfigCardSkinUpgradeLevel> rareUpgradeLevels; //Field offset: 0x20
	[SerializeField]
	private List<ConfigCardSkinUpgradeLevel> epicUpgradeLevels; //Field offset: 0x28
	[SerializeField]
	private List<ConfigCardSkinUpgradeLevel> legendaryUpgradeLevels; //Field offset: 0x30
	[SerializeField]
	private string rareSkinColorHex; //Field offset: 0x38
	[SerializeField]
	private string epicSkinColorHex; //Field offset: 0x40
	[SerializeField]
	private string legendarySkinColorHex; //Field offset: 0x48
	[SerializeField]
	private ResourceType resetResourceType; //Field offset: 0x50
	[SerializeField]
	private int resetResourcePrice; //Field offset: 0x54
	[SerializeField]
	private int resourceConversionRate; //Field offset: 0x58
	[SerializeField]
	private bool isCardSkinsLocked; //Field offset: 0x5C
	[SerializeField]
	private int avatarSkinUnlockLevel; //Field offset: 0x60

	public override int AvatarSkinUnlockLevel
	{
		 get { } //Length: 8
	}

	public override string EpicSkinColorHex
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigCardSkinUpgradeLevel> EpicUpgradeLevels
	{
		 get { } //Length: 8
	}

	public override bool IsCardSkinsLocked
	{
		 get { } //Length: 8
	}

	public override string LegendarySkinColorHex
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigCardSkinUpgradeLevel> LegendaryUpgradeLevels
	{
		 get { } //Length: 8
	}

	public override string RareSkinColorHex
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigCardSkinUpgradeLevel> RareUpgradeLevels
	{
		 get { } //Length: 8
	}

	public override int ResetResourcePrice
	{
		 get { } //Length: 8
	}

	public override ResourceType ResetResourceType
	{
		 get { } //Length: 8
	}

	public override int ResourceConversionRate
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigCardSkin> Skins
	{
		 get { } //Length: 8
	}

	public ConfigCardSkins() { }

	public override int get_AvatarSkinUnlockLevel() { }

	public override string get_EpicSkinColorHex() { }

	public override IReadOnlyList<IConfigCardSkinUpgradeLevel> get_EpicUpgradeLevels() { }

	public override bool get_IsCardSkinsLocked() { }

	public override string get_LegendarySkinColorHex() { }

	public override IReadOnlyList<IConfigCardSkinUpgradeLevel> get_LegendaryUpgradeLevels() { }

	public override string get_RareSkinColorHex() { }

	public override IReadOnlyList<IConfigCardSkinUpgradeLevel> get_RareUpgradeLevels() { }

	public override int get_ResetResourcePrice() { }

	public override ResourceType get_ResetResourceType() { }

	public override int get_ResourceConversionRate() { }

	public override IReadOnlyList<IConfigCardSkin> get_Skins() { }

}

