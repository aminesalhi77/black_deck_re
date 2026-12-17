namespace Facebook.Unity;

internal class AbortDialogResult : ResultBase, IDialogResult, IResult
{
	private bool Success { set; }

	internal AbortDialogResult(ResultContainer resultContainer)
		: base(null)
	{
	}
}
