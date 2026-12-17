namespace BlackDeck;

public interface ILogger
{
	DelegateString ZLogInformation { get; }

	DelegateString ZLogDebug { get; }

	DelegateString ZLogError { get; }

	DelegateString ZLogWarning { get; }
}
