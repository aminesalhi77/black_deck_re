namespace BlackDeck;

[NullableContext(1)]
public interface ILoadingTask
{

	public bool Complete
	{
		 get { } //Length: 0
	}

	public float DurationExecute
	{
		 get { } //Length: 0
	}

	public float DurationWait
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public Exception Exception
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public bool Executed
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public float TimeStart
	{
		 get { } //Length: 0
	}

	public bool get_Complete() { }

	public float get_DurationExecute() { }

	public float get_DurationWait() { }

	[NullableContext(2)]
	public Exception get_Exception() { }

	public bool get_Executed() { }

	public string get_Id() { }

	public float get_TimeStart() { }

}

