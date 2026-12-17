namespace Facebook.Unity;

internal class GetCurrentGamingContextResult : ResultBase, IGetCurrentGamingContextResult, IResult
{
	public string ContextId { get; private set; }

	internal GetCurrentGamingContextResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
