namespace BlackDeck;

[NullableContext(1)]
public interface IDataRequest
{

	public string Error
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsFinished
	{
		 get { } //Length: 0
	}

	public bool IsForced
	{
		 get { } //Length: 0
	}

	public bool IsNeedLogs
	{
		 get { } //Length: 0
	}

	public string OperationId
	{
		 get { } //Length: 0
	}

	[JsonIgnore]
	public IDataRequestResult Result
	{
		 get { } //Length: 0
	}

	public bool Success
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string get_Error() { }

	public bool get_IsFinished() { }

	public bool get_IsForced() { }

	public bool get_IsNeedLogs() { }

	public string get_OperationId() { }

	public IDataRequestResult get_Result() { }

	public bool get_Success() { }

	public void InvokeOnComplete() { }

	public void InvokeOnError() { }

	public void set_Error(string value) { }

	public void set_Success(bool value) { }

	public void SetupSeed(int seed) { }

}

