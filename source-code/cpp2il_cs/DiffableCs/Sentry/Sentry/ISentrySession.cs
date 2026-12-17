namespace Sentry;

[NullableContext(2)]
public interface ISentrySession
{

	public string DistinctId
	{
		 get { } //Length: 0
	}

	public string Environment
	{
		 get { } //Length: 0
	}

	public int ErrorCount
	{
		 get { } //Length: 0
	}

	public SentryId Id
	{
		 get { } //Length: 0
	}

	public string IpAddress
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public string Release
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public DateTimeOffset StartTimestamp
	{
		 get { } //Length: 0
	}

	public string UserAgent
	{
		 get { } //Length: 0
	}

	public string get_DistinctId() { }

	public string get_Environment() { }

	public int get_ErrorCount() { }

	public SentryId get_Id() { }

	public string get_IpAddress() { }

	[NullableContext(1)]
	public string get_Release() { }

	public DateTimeOffset get_StartTimestamp() { }

	public string get_UserAgent() { }

}

