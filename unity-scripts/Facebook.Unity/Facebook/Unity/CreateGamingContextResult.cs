namespace Facebook.Unity;

internal class CreateGamingContextResult : ResultBase, ICreateGamingContextResult, IResult
{
	public string ContextId { get; private set; }

	internal CreateGamingContextResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
