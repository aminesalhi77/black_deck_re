namespace BlackDeck;

[NullableContext(1)]
public interface ILootPackage
{

	public string AdditionalIcon
	{
		 get { } //Length: 0
	}

	public Color Color
	{
		 get { } //Length: 0
	}

	public string Description
	{
		 get { } //Length: 0
	}

	public IGameItemGroup GameItemGroup
	{
		 get { } //Length: 0
	}

	public LootGroupType GroupMode
	{
		 get { } //Length: 0
	}

	public string Icon
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public int SortPriority
	{
		 get { } //Length: 0
	}

	public string get_AdditionalIcon() { }

	public Color get_Color() { }

	public string get_Description() { }

	public IGameItemGroup get_GameItemGroup() { }

	public LootGroupType get_GroupMode() { }

	public string get_Icon() { }

	public string get_Id() { }

	public string get_Name() { }

	public int get_SortPriority() { }

}

