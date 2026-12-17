namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventCardSkinAssigned : IDataEventBase, IEventBase
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public string SkinId
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public string get_SkinId() { }

}

