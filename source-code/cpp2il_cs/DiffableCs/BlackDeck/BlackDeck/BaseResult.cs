namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseResult : IDataRequestResult
{
	public readonly List<IDataEventBase> Events; //Field offset: 0x10

	private override IReadOnlyList<IDataEventBase> BlackDeck.IDataRequestResult.Events
	{
		private get { } //Length: 8
	}

	protected BaseResult() { }

	private override IReadOnlyList<IDataEventBase> BlackDeck.IDataRequestResult.get_Events() { }

}

