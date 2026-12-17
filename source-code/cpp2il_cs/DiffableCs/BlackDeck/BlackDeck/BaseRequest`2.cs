namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseRequest : IDataRequest<TRequest, TResult>, IDataRequest
{
	[CompilerGenerated]
	private int <RandomSeed>k__BackingField; //Field offset: 0x0
	[JsonProperty("date_time")]
	private DateTime _dateTime; //Field offset: 0x0
	[CompilerGenerated]
	private bool <Success>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <Error>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private TResult <Result>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Action<TRequest> <OnComplete>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Action<TRequest> <OnError>k__BackingField; //Field offset: 0x0

	[JsonIgnore]
	private override IDataRequestResult BlackDeck.IDataRequest.Result
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	public DateTime DateTime
	{
		 get { } //Length: 148
	}

	[JsonIgnore]
	public override string Error
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsFinished
	{
		 get { } //Length: 48
	}

	[JsonProperty("is_forced")]
	public override bool IsForced
	{
		 get { } //Length: 8
	}

	[JsonProperty("is_need_logs")]
	public override bool IsNeedLogs
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override Action<TRequest> OnComplete
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override Action<TRequest> OnError
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("operation_id")]
	public override string OperationId
	{
		 get { } //Length: 40
	}

	[JsonProperty("random_seed")]
	public private int RandomSeed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public override TResult Result
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override bool Success
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	protected BaseRequest`2() { }

	private override IDataRequestResult BlackDeck.IDataRequest.get_Result() { }

	public DateTime get_DateTime() { }

	[CompilerGenerated]
	public override string get_Error() { }

	public override bool get_IsFinished() { }

	public override bool get_IsForced() { }

	public override bool get_IsNeedLogs() { }

	[CompilerGenerated]
	public override Action<TRequest> get_OnComplete() { }

	[CompilerGenerated]
	public override Action<TRequest> get_OnError() { }

	public override string get_OperationId() { }

	[CompilerGenerated]
	public int get_RandomSeed() { }

	[CompilerGenerated]
	public override TResult get_Result() { }

	[CompilerGenerated]
	public override bool get_Success() { }

	public override void InvokeOnComplete() { }

	public override void InvokeOnError() { }

	[CompilerGenerated]
	public override void set_Error(string value) { }

	[CompilerGenerated]
	public override void set_OnComplete(Action<TRequest> value) { }

	[CompilerGenerated]
	public override void set_OnError(Action<TRequest> value) { }

	[CompilerGenerated]
	private void set_RandomSeed(int value) { }

	[CompilerGenerated]
	public override void set_Result(TResult value) { }

	[CompilerGenerated]
	public override void set_Success(bool value) { }

	public override void SetupSeed(int seed) { }

	public virtual string ToString() { }

}

