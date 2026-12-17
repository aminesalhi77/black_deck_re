namespace Sentry;

public interface ITransactionData : ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike
{

	[Nullable(2)]
	public string Platform
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	[NullableContext(2)]
	public string get_Platform() { }

}

