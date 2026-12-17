namespace BlackDeck.Data;

[NullableContext(1)]
public interface IFuseSelectCardChanged : IDataEventBase, IEventBase
{

	public string FullCardId
	{
		 get { } //Length: 0
	}

	public string FuseId
	{
		 get { } //Length: 0
	}

	public int SlotIndex
	{
		 get { } //Length: 0
	}

	public string get_FullCardId() { }

	public string get_FuseId() { }

	public int get_SlotIndex() { }

}

