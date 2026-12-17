namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelCardSkin
{

	public string AttachedCardId
	{
		 get { } //Length: 0
	}

	public bool IsSelected
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public string SkinId
	{
		 get { } //Length: 0
	}

	public string get_AttachedCardId() { }

	public bool get_IsSelected() { }

	public int get_Level() { }

	public string get_SkinId() { }

}

