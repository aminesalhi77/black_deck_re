namespace Facebook.Unity;

internal class SwitchGamingContextResult : ResultBase, ISwitchGamingContextResult, IResult
{
	public string ContextId { get; private set; }

	internal SwitchGamingContextResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
