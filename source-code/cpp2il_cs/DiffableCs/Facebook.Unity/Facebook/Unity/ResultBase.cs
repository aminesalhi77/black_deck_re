namespace Facebook.Unity;

internal abstract class ResultBase : IInternalResult, IResult
{
	[CompilerGenerated]
	private string <Error>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IDictionary<String, String> <ErrorDictionary>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IDictionary<String, Object> <ResultDictionary>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <RawResult>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <Cancelled>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <CallbackId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<Int64> <CanvasErrorCode>k__BackingField; //Field offset: 0x40

	public override string CallbackId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool Cancelled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	protected private Nullable<Int64> CanvasErrorCode
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override string Error
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IDictionary<String, String> ErrorDictionary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string RawResult
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IDictionary<String, Object> ResultDictionary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal ResultBase(ResultContainer result) { }

	internal ResultBase(ResultContainer result, string error, bool cancelled) { }

	[CompilerGenerated]
	public override string get_CallbackId() { }

	[CompilerGenerated]
	public override bool get_Cancelled() { }

	[CompilerGenerated]
	protected Nullable<Int64> get_CanvasErrorCode() { }

	[CompilerGenerated]
	public override string get_Error() { }

	[CompilerGenerated]
	public override IDictionary<String, String> get_ErrorDictionary() { }

	[CompilerGenerated]
	public override string get_RawResult() { }

	[CompilerGenerated]
	public override IDictionary<String, Object> get_ResultDictionary() { }

	private static string GetCallbackId(IDictionary<String, Object> result) { }

	private static bool GetCancelledValue(IDictionary<String, Object> result) { }

	private static string GetErrorValue(IDictionary<String, Object> result) { }

	protected void Init(ResultContainer result, string error, bool cancelled, string callbackId) { }

	[CompilerGenerated]
	protected override void set_CallbackId(string value) { }

	[CompilerGenerated]
	protected override void set_Cancelled(bool value) { }

	[CompilerGenerated]
	private void set_CanvasErrorCode(Nullable<Int64> value) { }

	[CompilerGenerated]
	protected override void set_Error(string value) { }

	[CompilerGenerated]
	protected override void set_ErrorDictionary(IDictionary<String, String> value) { }

	[CompilerGenerated]
	protected override void set_RawResult(string value) { }

	[CompilerGenerated]
	protected override void set_ResultDictionary(IDictionary<String, Object> value) { }

	public virtual string ToString() { }

}

