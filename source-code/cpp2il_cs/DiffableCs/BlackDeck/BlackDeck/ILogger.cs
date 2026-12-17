namespace BlackDeck;

[NullableContext(1)]
public interface ILogger
{

	public DelegateString ZLogDebug
	{
		 get { } //Length: 0
	}

	public DelegateString ZLogError
	{
		 get { } //Length: 0
	}

	public DelegateString ZLogInformation
	{
		 get { } //Length: 0
	}

	public DelegateString ZLogWarning
	{
		 get { } //Length: 0
	}

	public DelegateString get_ZLogDebug() { }

	public DelegateString get_ZLogError() { }

	public DelegateString get_ZLogInformation() { }

	public DelegateString get_ZLogWarning() { }

}

