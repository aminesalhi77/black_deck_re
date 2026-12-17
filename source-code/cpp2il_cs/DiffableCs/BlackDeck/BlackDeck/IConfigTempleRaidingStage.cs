namespace BlackDeck;

[NullableContext(1)]
public interface IConfigTempleRaidingStage
{

	public Color BackgroundColor
	{
		 get { } //Length: 0
	}

	public string DoorId
	{
		 get { } //Length: 0
	}

	public Vector2Int FieldSize
	{
		 get { } //Length: 0
	}

	public string LootPackage
	{
		 get { } //Length: 0
	}

	public Color get_BackgroundColor() { }

	public string get_DoorId() { }

	public Vector2Int get_FieldSize() { }

	public string get_LootPackage() { }

}

