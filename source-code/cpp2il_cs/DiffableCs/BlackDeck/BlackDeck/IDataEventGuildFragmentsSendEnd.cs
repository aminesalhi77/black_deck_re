namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventGuildFragmentsSendEnd : IDataEventBase, IEventBase
{

	public string HelpId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> Loot
	{
		 get { } //Length: 0
	}

	public string get_HelpId() { }

	public IReadOnlyList<IDataModelItem> get_Loot() { }

}

