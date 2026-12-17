namespace BlackDeck;

[NullableContext(1)]
public interface IConfigFoil
{

	public IReadOnlyList<IConfigFoilLevel> ConfigFoilLevels
	{
		 get { } //Length: 0
	}

	public ResourceType EssenceResourceType
	{
		 get { } //Length: 0
	}

	public string EssenceShopPackCategory
	{
		 get { } //Length: 0
	}

	public int MaxFoilLevel
	{
		 get { } //Length: 0
	}

	public int CalculateReturnEssenceAmount(RarityType rarityType, int foilLevel) { }

	public IReadOnlyList<IConfigFoilLevel> get_ConfigFoilLevels() { }

	public ResourceType get_EssenceResourceType() { }

	public string get_EssenceShopPackCategory() { }

	public int get_MaxFoilLevel() { }

	public IConfigFoilLevel GetFoilLevelConfigByLevel(int foilLevel) { }

	public bool IsMaxFoilLevel(int foilLevel) { }

}

