namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventCardSkinSelected : IDataEventBase, IEventBase
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public string SkinIdAfter
	{
		 get { } //Length: 0
	}

	public string SkinIdBefore
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public string get_SkinIdAfter() { }

	public string get_SkinIdBefore() { }

}

