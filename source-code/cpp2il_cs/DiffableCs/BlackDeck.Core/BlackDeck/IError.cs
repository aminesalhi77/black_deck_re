namespace BlackDeck;

[NullableContext(1)]
public interface IError
{

	public string Description
	{
		 get { } //Length: 0
	}

	public string Message
	{
		 get { } //Length: 0
	}

	public string UserReadableMessage
	{
		 get { } //Length: 0
	}

	public string get_Description() { }

	public string get_Message() { }

	public string get_UserReadableMessage() { }

}

