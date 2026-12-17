namespace BlackDeck;

public interface IDataFragmentSummonEvent : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public IConfigCard CardConfig
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public IConfigCard get_CardConfig() { }

}

