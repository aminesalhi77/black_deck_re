namespace BlackDeck;

public interface IError
{
	string UserReadableMessage { get; }

	string Message { get; }

	string Description { get; }
}
