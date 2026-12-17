namespace BlackDeck;

public interface IDataEventLootOverflowToMail : IDataEventBase, IEventBase
{

	public bool IsCards
	{
		 get { } //Length: 0
	}

	public bool IsEquipments
	{
		 get { } //Length: 0
	}

	public bool IsWaitReact
	{
		 get { } //Length: 0
	}

	public bool get_IsCards() { }

	public bool get_IsEquipments() { }

	public bool get_IsWaitReact() { }

}

