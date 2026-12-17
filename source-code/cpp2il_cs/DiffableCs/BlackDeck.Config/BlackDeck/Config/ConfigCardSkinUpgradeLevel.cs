namespace BlackDeck.Config;

public sealed class ConfigCardSkinUpgradeLevel : BaseConfig, IConfigCardSkinUpgradeLevel
{
	[SerializeField]
	private int level; //Field offset: 0x18
	[SerializeField]
	private int price; //Field offset: 0x1C
	[SerializeField]
	private ResourceType resourceType; //Field offset: 0x20

	public override int Level
	{
		 get { } //Length: 8
	}

	public override int Price
	{
		 get { } //Length: 8
	}

	public override ResourceType ResourceType
	{
		 get { } //Length: 8
	}

	public ConfigCardSkinUpgradeLevel() { }

	public override int get_Level() { }

	public override int get_Price() { }

	public override ResourceType get_ResourceType() { }

}

