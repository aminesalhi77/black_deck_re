namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventPlayerNameChanged : IDataEventBase, IEventBase
{

	public string NewName
	{
		 get { } //Length: 0
	}

	public string OldName
	{
		 get { } //Length: 0
	}

	public string get_NewName() { }

	public string get_OldName() { }

}

