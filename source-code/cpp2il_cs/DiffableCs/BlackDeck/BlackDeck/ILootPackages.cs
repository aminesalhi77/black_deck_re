namespace BlackDeck;

[NullableContext(1)]
public interface ILootPackages
{

	public IReadOnlyList<ILootPackage> LootPackageConfigs
	{
		 get { } //Length: 0
	}

	public ILootPackage Get(string id) { }

	public IReadOnlyList<ILootPackage> get_LootPackageConfigs() { }

}

