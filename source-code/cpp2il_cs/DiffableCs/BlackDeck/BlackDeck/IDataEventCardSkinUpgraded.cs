namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventCardSkinUpgraded : IDataEventBase, IEventBase
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<ResourceType, Int32> Price
	{
		 get { } //Length: 0
	}

	public string SkinId
	{
		 get { } //Length: 0
	}

	public string Source
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public IReadOnlyDictionary<ResourceType, Int32> get_Price() { }

	public string get_SkinId() { }

	public string get_Source() { }

}

