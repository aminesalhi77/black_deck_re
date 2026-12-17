namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class ExceptionWithCustomStackTrace : Exception
{
	private string unityStackTrace; //Field offset: 0x90

	public virtual string StackTrace
	{
		 get { } //Length: 8
	}

	public ExceptionWithCustomStackTrace(string message, string stackTrace) { }

	public ExceptionWithCustomStackTrace(string message, Exception originalException) { }

	public virtual string get_StackTrace() { }

}

