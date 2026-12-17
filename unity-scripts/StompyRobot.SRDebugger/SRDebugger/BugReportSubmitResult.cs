namespace SRDebugger;

public sealed class BugReportSubmitResult
{
	public static BugReportSubmitResult Success => null;

	public bool IsSuccessful { get; }

	public string ErrorMessage { get; }

	public static BugReportSubmitResult Error(string errorMessage)
	{
		return null;
	}

	private BugReportSubmitResult(bool successful, string error)
	{
	}
}
