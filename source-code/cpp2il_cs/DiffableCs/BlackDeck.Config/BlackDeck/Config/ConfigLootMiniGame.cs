namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigLootMiniGame : IConfigLootMiniGame
{
	[SerializeField]
	private string _lootImage; //Field offset: 0x10
	[SerializeField]
	private string _transformationImage; //Field offset: 0x18
	[SerializeField]
	private ConfigLootFactorMiniGame _lootFactor; //Field offset: 0x20

	public override IConfigLootFactorMiniGame LootFactor
	{
		 get { } //Length: 8
	}

	public override string LootImage
	{
		 get { } //Length: 8
	}

	public override string TransformationImage
	{
		 get { } //Length: 8
	}

	internal ConfigLootMiniGame(LootFactorType type, int factorValue) { }

	internal ConfigLootMiniGame(string lootImage, string transformationImage, string factorType, int factorValue) { }

	public override IConfigLootFactorMiniGame get_LootFactor() { }

	public override string get_LootImage() { }

	public override string get_TransformationImage() { }

}

