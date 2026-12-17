namespace SRDebugger;

[Nullable(0)]
[NullableContext(1)]
public sealed class BugReportSubmitResult
{
	[CompilerGenerated]
	private readonly bool <IsSuccessful>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <ErrorMessage>k__BackingField; //Field offset: 0x18

	public string ErrorMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsSuccessful
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public static BugReportSubmitResult Success
	{
		 get { } //Length: 108
	}

	private BugReportSubmitResult(bool successful, string error) { }

	public static BugReportSubmitResult Error(string errorMessage) { }

	[CompilerGenerated]
	public string get_ErrorMessage() { }

	[CompilerGenerated]
	public bool get_IsSuccessful() { }

	public static BugReportSubmitResult get_Success() { }

}

