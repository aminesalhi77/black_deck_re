namespace Facebook.Unity;

internal class ChooseGamingContextResult : ResultBase, IChooseGamingContextResult, IResult
{
	public string ContextId { get; private set; }

	internal ChooseGamingContextResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
